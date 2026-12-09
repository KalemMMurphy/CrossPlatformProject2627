
using ReadingTracker.Models;

namespace ReadingTracker.Views;

public partial class LibraryPage : ContentPage
{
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
            ? "1 book in your library"
            : $"{books.Count} books in your library";
    }
}

