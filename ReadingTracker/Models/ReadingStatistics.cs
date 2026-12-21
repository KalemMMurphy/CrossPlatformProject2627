
namespace ReadingTracker.Models;

// Holds calculated reading statistics for the user.
public class ReadingStatistics
{
    // Total number of books marked as completed.
    public int TotalBooksCompleted { get; set; }

    // The user's annual reading goal.
    public int AnnualGoal { get; set; }

    // Percentage of the annual goal completed.
    public double GoalProgress { get; set; }

    // Average rating of books that have been rated.
    public double AverageRating { get; set; }

    // Number of books completed in each month.
    public Dictionary<string, int> MonthlyCompletedBooks { get; set; } = new();

    // Number of completed books by each author.
    public Dictionary<string, int> BooksByAuthor { get; set; } = new();
}
