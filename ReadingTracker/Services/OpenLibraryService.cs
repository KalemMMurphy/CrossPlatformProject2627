
using System.Text.Json;
using System.Text.Json.Serialization;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

public class OpenLibraryService
{
    private readonly HttpClient _httpClient;

    public OpenLibraryService()
    {
        _httpClient = new HttpClient();

        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ReadingTracker/1.0"
        );
    }

    public async Task<List<Book>> SearchBooksAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<Book>();

        string encodedSearch = Uri.EscapeDataString(searchTerm);

        string url =
            $"https://openlibrary.org/search.json?q={encodedSearch}" +
            "&fields=key,title,author_name,first_publish_year,cover_i,edition_count" +
            "&limit=20";

        try
        {
            HttpResponseMessage response =
                await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            string json =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<OpenLibraryResponse>(json);

            if (result?.Docs == null)
                return new List<Book>();

            return result.Docs.Select(book => new Book
            {
                Key = book.Key ?? string.Empty,
                Title = book.Title ?? "Unknown Title",
                Author = book.AuthorName?.FirstOrDefault()
                         ?? "Unknown Author",
                FirstPublishYear = book.FirstPublishYear,
                CoverId = book.CoverId,
                EditionCount = book.EditionCount ?? 0

            }).ToList();
        }
        catch (HttpRequestException)
        {
            return new List<Book>();
        }
        catch (JsonException)
        {
            return new List<Book>();
        }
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

