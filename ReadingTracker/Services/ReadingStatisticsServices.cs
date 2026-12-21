

using ReadingTracker.Models;

namespace ReadingTracker.Services;

// Calculates reading statistics using the user's saved library.
public class ReadingStatisticsService
{
    public ReadingStatistics CalculateStatistics()
    {
        int readingYear = App.CurrentData.ReadingYear;

        // Include completed books with a completion date in the reading year.
        // Also include completed books without a date, so they aren't missed.
        List<Book> completedBooks = App.CurrentData.Library
            .Where(book => book.ReadingStatus == "Completed")
            .ToList();

        List<Book> yearlyCompletedBooks = completedBooks
            .Where(book =>
                !book.DateCompleted.HasValue ||
                book.DateCompleted.Value.Year == readingYear)
            .ToList();

        // Calculate the average rating from books that have a rating.
        List<Book> ratedBooks = App.CurrentData.Library
            .Where(book => book.Rating.HasValue)
            .ToList();

        double averageRating = ratedBooks.Count > 0
            ? ratedBooks.Average(book => book.Rating!.Value)
            : 0;

        // Count completed books by month when a completion date is available.
        Dictionary<string, int> monthlyCompletedBooks = Enumerable
            .Range(1, 12)
            .ToDictionary(
                month => new DateTime(readingYear, month, 1).ToString("MMMM"),
                month => yearlyCompletedBooks.Count(book =>
                    book.DateCompleted.HasValue &&
                    book.DateCompleted.Value.Year == readingYear &&
                    book.DateCompleted.Value.Month == month)
            );

        // Count completed books by author.
        Dictionary<string, int> booksByAuthor = completedBooks
            .GroupBy(book => book.Author)
            .ToDictionary(
                group => group.Key,
                group => group.Count()
            );

        int annualGoal = App.CurrentData.AnnualReadingGoal;

        double goalProgress = annualGoal > 0
            ? (double)yearlyCompletedBooks.Count / annualGoal * 100
            : 0;

        return new ReadingStatistics
        {
            TotalBooksCompleted = yearlyCompletedBooks.Count,
            AnnualGoal = annualGoal,
            GoalProgress = goalProgress,
            AverageRating = averageRating,
            MonthlyCompletedBooks = monthlyCompletedBooks,
            BooksByAuthor = booksByAuthor
        };
    }
}
