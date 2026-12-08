
using ReadingTracker.Services;
using ReadingTracker.Models;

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

    // Runs when the user clicks the Add to My Library button.
    private async void OnAddBookClicked(object? sender, EventArgs e)
    {
        // Check that the sender is a button containing a Book object.
        if (sender is Button button &&
            button.CommandParameter is Book selectedBook)
        {
            // Check whether the book is already in the personal library.
            bool alreadyAdded = App.CurrentData.Library.Any(
                book => book.Key == selectedBook.Key
            );

            if (alreadyAdded)
            {
                await DisplayAlertAsync(
                    "Already Added",
                    "This book is already in your library.",
                    "OK"
                );

                return;
            }

            // Add the selected book to the personal library.
            App.CurrentData.Library.Add(selectedBook);

            // Save the updated library to the JSON file.
            await App.SaveCurrentDataAsync();

            // Confirm that the book was added successfully.
            await DisplayAlertAsync(
                "Book Added",
                $"{selectedBook.Title} has been added to your library.",
                "OK"
            );
        }
    }

}
