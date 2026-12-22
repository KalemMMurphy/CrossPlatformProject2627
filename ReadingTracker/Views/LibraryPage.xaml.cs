
using ReadingTracker.Models;
using ReadingTracker.Services;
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
        LoadLibrarySortPreference();
        LoadLibrary();
    }

    // Load the sorting preference saved in Settings.
    private void LoadLibrarySortPreference()
    {
        LibrarySortPicker.SelectedIndex =
            App.CurrentData.LibrarySortPreference switch
            {
                "Title A-Z" => 0,
                "Author A-Z" => 1,
                "Highest Rating" => 2,
                _ => 0
            };
    }

    // Refresh the sorting preference whenever the Library page appears.
    protected override void OnAppearing()
    {
        base.OnAppearing();

        LoadLibrarySortPreference();
        ApplyLibraryFilters();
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

            // Record the completion date when the book is marked Completed.
            if (selectedBook.ReadingStatus == "Completed")
            {
                selectedBook.DateCompleted ??= DateTime.Now;

                // Set the current page to the final page if known.
                if (selectedBook.TotalPages.HasValue)
                {
                    selectedBook.CurrentPage = selectedBook.TotalPages.Value;
                }
            }
            else
            {
                // Remove the completion date if the status changes.
                selectedBook.DateCompleted = null;
            }

            // Save the updated reading progress and completion date.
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

    // Searches the library when the user types.
    private void OnLibrarySearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        ApplyLibraryFilters();
    }

    // Applies the selected status filter and sort order.
    private void OnLibraryFilterChanged(object? sender, EventArgs e)
    {
        ApplyLibraryFilters();
    }

    // Filters and sorts the books displayed in the library.
    private void ApplyLibraryFilters()
    {
        List<Book> books = App.CurrentData.Library.ToList();

        // Search by title or author.
        string searchText = LibrarySearchBar.Text?.Trim() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            books = books.Where(book =>
                book.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                book.Author.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Filter by reading status.
        if (LibraryStatusFilter.SelectedIndex > 0)
        {
            string selectedStatus = LibraryStatusFilter.SelectedItem?.ToString() ?? string.Empty;

            books = books
                .Where(book => book.ReadingStatus == selectedStatus)
                .ToList();
        }

        // Sort the displayed books.
        switch (LibrarySortPicker.SelectedIndex)
        {
            case 0:
                books = books.OrderBy(book => book.Title).ToList();
                break;

            case 1:
                books = books.OrderBy(book => book.Author).ToList();
                break;

            case 2:
                books = books
                    .OrderByDescending(book => book.Rating ?? 0)
                    .ToList();
                break;
        }

        // Refresh the displayed collection.
        LibraryBookCollection.ItemsSource = books;

        // Update the book count.
        BookCountLabel.Text = books.Count == 1
            ? "1 book displayed"
            : $"{books.Count} books displayed";
    }

    private async void OnExportLibraryClicked(object? sender, EventArgs e)
    {
        if (App.CurrentData.Library.Count == 0)
        {
            await DisplayAlertAsync(
                "Empty Library",
                "Add some books before exporting your library.",
                "OK");

            return;
        }

        try
        {
            LibraryExportService exportService = new LibraryExportService();

            string filePath = await exportService.ExportLibraryAsync();

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Export Reading Tracker Library",
                File = new ShareFile(filePath)
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Library export error: {ex.Message}");

            await DisplayAlertAsync(
                "Export Failed",
                "Unable to export your library. Please try again.",
                "OK");
        }
    }


}






