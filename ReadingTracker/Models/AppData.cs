
using System.Collections.Generic;

namespace ReadingTracker.Models;

public class AppData
{
    // Personal book collection.
    public List<Book> Library { get; set; } = new();

    // Cached Open Library search results.
    public Dictionary<string, List<Book>> SearchCache { get; set; } = new();

    // Annual reading challenge target.
    public int AnnualReadingGoal { get; set; } = 12;

    // Reading year.
    public int ReadingYear { get; set; } = DateTime.Now.Year;

    // Saved profile picture path.
    public string ProfilePicturePath { get; set; } = string.Empty;

    // App theme preference.
    public string Theme { get; set; } = "Light";

    // Preferred library sorting option.
    public string LibrarySortPreference { get; set; } = "Title A-Z";

    // Default status for newly added books.
    public string DefaultReadingStatus { get; set; } = "Want to Read";
}

