
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class SearchPage : ContentPage
{
	private readonly OpenLibraryService _openLibraryService;

	public SearchPage()
	{
		InitializeComponent();

		_openLibraryService = new OpenLibraryService();
	}

	private async void OnSearchButtonPressed(object? sender, EventArgs e)
	{
		string searchTerm = BookSearchBar.Text?.Trim() ?? string.Empty;

		if (string.IsNullOrWhiteSpace(searchTerm))
		{
			MessageLabel.Text = "Please enter a book title or author.";
			return;
		}

		LoadingIndicator.IsVisible = true;
		LoadingIndicator.IsRunning = true;
		MessageLabel.Text = "Searching...";
		SearchResults.ItemsSource = null;

		try
		{
			var books = await _openLibraryService.SearchBooksAsync(searchTerm);

			SearchResults.ItemsSource = books;

			MessageLabel.Text = books.Count == 0
				? "No books found. Try another search."
				: $"Found {books.Count} books.";
		}
		finally
		{
			LoadingIndicator.IsRunning = false;
			LoadingIndicator.IsVisible = false;
		}
	}
}
