
using System.Text;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

public class LibraryExportService
{
    public async Task<string> ExportLibraryAsync()
    {
        // Create the CSV file in the app's cache directory.
        string filePath = Path.Combine(
            FileSystem.CacheDirectory,
            "ReadingTrackerLibrary.csv");

        StringBuilder csv = new();

        // Add the spreadsheet column headings.
        csv.AppendLine(
            "Title,Author,Reading Status,Current Page,Total Pages,Rating,Review,Date Completed");

        // Add each book to the CSV file.
        foreach (Book book in App.CurrentData.Library)
        {
            string[] values =
            {
                book.Title,
                book.Author,
                book.ReadingStatus,
                book.CurrentPage.ToString(),
                book.TotalPages?.ToString() ?? "",
                book.Rating?.ToString() ?? "",
                book.Review,
                book.DateCompleted?.ToString("dd-MM-yyyy") ?? ""
            };

            // Escape commas, quotation marks and line breaks.
            string csvLine = string.Join(
                ",",
                values.Select(EscapeCsvValue));

            csv.AppendLine(csvLine);
        }

        await File.WriteAllTextAsync(
            filePath,
            csv.ToString(),
            Encoding.UTF8);

        return filePath;
    }

    private string EscapeCsvValue(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
