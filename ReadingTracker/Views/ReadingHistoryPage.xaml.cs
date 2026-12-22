
using ReadingTracker.Models;

namespace ReadingTracker.Views;

public partial class ReadingHistoryPage : ContentPage
{
    public ReadingHistoryPage()
    {
        InitializeComponent();
        LoadReadingHistory();
    }

    private void LoadReadingHistory()
    {
        // Get books marked as completed that have a completion date.
        List<Book> completedBooks = App.CurrentData.Library
            .Where(book =>
                book.ReadingStatus == "Completed" &&
                book.DateCompleted.HasValue)
            .OrderByDescending(book => book.DateCompleted)
            .ToList();

        // Update the number of books in the reading history.
        HistoryCountLabel.Text =
            $"{completedBooks.Count} books completed";

        // Display the completed books, newest first.
        HistoryCollection.ItemsSource = completedBooks;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadReadingHistory();
    }
}
