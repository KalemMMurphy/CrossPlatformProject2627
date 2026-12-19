namespace ReadingTracker.Models;

public class  Book
{
    public int Id { get; set; }
    // open library info

    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = "Unknown Author";
    public int? FirstPublishYear { get; set; }
    public int? CoverId {get; set;}
    public int EditionCount { get; set; }

    //Personal Reading Info
    public string ReadingStatus { get; set; } = "Want to Read";
    public int CurrentPage { get; set; } 
    public int? TotalPages { get; set; }
    public double ReadingProgress =>
        TotalPages.HasValue && TotalPages.Value > 0
            ? (double)CurrentPage / TotalPages.Value * 100
            : 0;
    public double? Rating { get; set; }
    public string Review { get; set; } = string.Empty;
    public DateTime? DateCompleted { get; set; }

    //automatically creates cover url
    public string? CoverUrl =>
        CoverId.HasValue
        ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg"
        : null;
}

