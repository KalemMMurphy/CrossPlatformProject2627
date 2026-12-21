
using System.Text.Json;
using System.Text.Json.Serialization;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

// Provides book searching through the Open Library API.
public class OpenLibraryService
{
    private readonly HttpClient _httpClient;

    // Helps prevent multiple API requests running at once.
    private static readonly SemaphoreSlim RequestLock = new(1, 1);

    // Records when the previous API request was made.
    private static DateTime _lastRequestTime = DateTime.MinValue;

    public OpenLibraryService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ReadingTracker/1.0"
        );
    }

    // Existing method retained for compatibility with the current SearchPage.
    public async Task<List<Book>> SearchBooksAsync(string searchTerm)
    {
        SearchResult result = await SearchBooksWithStatusAsync(searchTerm);
        return result.Books;
    }

    // Searches Open Library and uses saved results as a cache.
    public async Task<SearchResult> SearchBooksWithStatusAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return new SearchResult
            {
                Books = new List<Book>(),
                Message = "Please enter a book title or author."
            };
        }

        string cacheKey = searchTerm.Trim().ToLowerInvariant();

        // Check for previously saved search results.
        if (App.CurrentData.SearchCache.TryGetValue(cacheKey, out List<Book>? cachedBooks))
        {
            return new SearchResult
            {
                Books = cachedBooks,
                Message = "Showing saved search results."
            };
        }

        string encodedSearch = Uri.EscapeDataString(searchTerm.Trim());

        string url =
            $"https://openlibrary.org/search.json?q={encodedSearch}" +
            "&fields=key,title,author_name,first_publish_year,cover_i,edition_count" +
            "&limit=20";

        try
        {
            // Wait until the previous request has finished.
            await RequestLock.WaitAsync();

            try
            {
                // Keep requests approximately one second apart.
                TimeSpan timeSinceLastRequest = DateTime.UtcNow - _lastRequestTime;

                if (timeSinceLastRequest < TimeSpan.FromSeconds(1))
                {
                    await Task.Delay(TimeSpan.FromSeconds(1) - timeSinceLastRequest);
                }

                _lastRequestTime = DateTime.UtcNow;

                HttpResponseMessage response = await _httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                OpenLibraryResponse? result =
                    JsonSerializer.Deserialize<OpenLibraryResponse>(json);

                if (result?.Docs == null)
                {
                    return new SearchResult
                    {
                        Books = new List<Book>(),
                        Message = "The search service returned an unexpected response."
                    };
                }

                List<Book> books = result.Docs.Select(book => new Book
                {
                    Key = book.Key ?? string.Empty,
                    Title = book.Title ?? "Unknown Title",
                    Author = book.AuthorName?.FirstOrDefault() ?? "Unknown Author",
                    FirstPublishYear = book.FirstPublishYear,
                    CoverId = book.CoverId,
                    EditionCount = book.EditionCount ?? 0
                }).ToList();

                // Save results for future searches.
                App.CurrentData.SearchCache[cacheKey] = books;

                // Persist the cache in the JSON file.
                await App.SaveCurrentDataAsync();

                return new SearchResult
                {
                    Books = books,
                    Message = books.Count == 0
                        ? "No books found. Try another search."
                        : "Search completed successfully."
                };
            }
            finally
            {
                RequestLock.Release();
            }
        }
        catch (HttpRequestException)
        {
            return GetCachedOrError(cacheKey);
        }
        catch (TaskCanceledException)
        {
            return GetCachedOrError(cacheKey, "The search timed out. Please check your connection.");
        }
        catch (JsonException)
        {
            return GetCachedOrError(cacheKey, "The search service returned invalid data.");
        }
        catch (IOException)
        {
            return GetCachedOrError(cacheKey, "Unable to save search results.");
        }
    }

    // Uses cached data if available, otherwise returns a clear error.
    private SearchResult GetCachedOrError(string cacheKey, string errorMessage = "Unable to connect to Open Library. Please check your internet connection.")
    {
        if (App.CurrentData.SearchCache.TryGetValue(cacheKey, out List<Book>? cachedBooks))
        {
            return new SearchResult
            {
                Books = cachedBooks,
                Message = "Connection failed. Showing saved search results."
            };
        }

        return new SearchResult
        {
            Books = new List<Book>(),
            Message = errorMessage
        };
    }

    // Represents the outcome of a search.
    public class SearchResult
    {
        public List<Book> Books { get; set; } = new();

        public string Message { get; set; } = string.Empty;
    }

    private class OpenLibraryResponse
    {
        [JsonPropertyName("docs")]
        public List<OpenLibraryBook>? Docs { get; set; }
    }

    private class OpenLibraryBook
    {
        [JsonPropertyName("key")]
        public string? Key { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("author_name")]
        public List<string>? AuthorName { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }

        [JsonPropertyName("edition_count")]
        public int? EditionCount { get; set; }
    }
}
