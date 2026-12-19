
using ReadingTracker.Models;

namespace ReadingTracker.Views;

public partial class LibraryPage : ContentPage
{
    // Stores the available reading statuses.
    public static List<string> StatusOptions { get; } = new()
    {
        "Want to Read",
        "Currently Reading",
        "Completed"
    };

    public LibraryPage()
    {
        InitializeComponent();

        // Load the user's saved books when the page is created.
        LoadLibrary();
    }

    // Displays the books stored in the personal library.
    private void LoadLibrary()
    {
        // Get the saved books from the application data.
        List<Book> books = App.CurrentData.Library;

        // Display the books in the CollectionView.
        LibraryBookCollection.ItemsSource = books;

        // Update the total number of saved books.
        BookCountLabel.Text = books.Count == 1
            ? "1 book saved"
            : $"{books.Count} books saved";
    }

    // Saves the reading progress entered for a book.
    private async void OnSaveProgressClicked(object? sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Book selectedBook)
        {
            if (selectedBook.CurrentPage < 0)
            {
                await DisplayAlertAsync(
                    "Invalid Page",
                    "The current page cannot be negative.",
                    "OK");

                return;
            }

            if (selectedBook.TotalPages.HasValue &&
                selectedBook.TotalPages.Value <= 0)
            {
                await DisplayAlertAsync(
                    "Invalid Page Count",
                    "The total number of pages must be greater than zero.",
                    "OK");

                return;
            }

            if (selectedBook.TotalPages.HasValue &&
                selectedBook.CurrentPage > selectedBook.TotalPages.Value)
            {
                await DisplayAlertAsync(
                    "Invalid Progress",
                    "The current page cannot exceed the total number of pages.",
                    "OK");

                return;
            }

            await App.SaveCurrentDataAsync();


            // Refresh the library so calculated progress bindings update.
            LibraryBookCollection.ItemsSource = null;
            LibraryBookCollection.ItemsSource = App.CurrentData.Library;

            await DisplayAlertAsync(
                "Progress Saved",
                $"Reading progress for {selectedBook.Title} has been saved.",
                "OK");
        }
    }


    // Saves the user's rating and review for a book.
    private async void OnSaveReviewClicked(object? sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Book selectedBook)
        {
            // Validate the rating if one has been entered.
            if (selectedBook.Rating.HasValue &&
                (selectedBook.Rating.Value < 1 ||
                 selectedBook.Rating.Value > 5))
            {
                await DisplayAlertAsync(
                    "Invalid Rating",
                    "Please enter a rating between 1 and 5.",
                    "OK");

                return;
            }

            // Save the rating and review to JSON.
            await App.SaveCurrentDataAsync();

            // Refresh the library display.
            LibraryBookCollection.ItemsSource = null;
            LibraryBookCollection.ItemsSource = App.CurrentData.Library;

            // Confirm that the information was saved.
            await DisplayAlertAsync(
                "Review Saved",
                $"Your rating and review for {selectedBook.Title} have been saved.",
                "OK");
        }
    }

}






