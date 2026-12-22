
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class StatisticsPage : ContentPage
{
    private readonly ReadingStatisticsService _statisticsService;

    public StatisticsPage()
    {
        InitializeComponent();

        _statisticsService = new ReadingStatisticsService();

        LoadStatistics();
    }

    private void LoadStatistics()
    {
        ReadingStatistics statistics =
            _statisticsService.CalculateStatistics();

        // Calculate the user's reading streak.
        ReadingStreakService streakService = new ReadingStreakService();
        ReadingStreak streak = streakService.CalculateStreak();

        // Display the streak information.
        CurrentStreakLabel.Text = $"{streak.CurrentStreak} days";
        LongestStreakLabel.Text = $"{streak.LongestStreak} days";

        LastReadingDateLabel.Text = streak.LastReadingDate.HasValue
            ? $"Last completion: {streak.LastReadingDate.Value:dd MMMM yyyy}"
            : "Last completion: No books completed yet";

        CompletedBooksLabel.Text =
            statistics.TotalBooksCompleted.ToString();

        GoalProgressLabel.Text =
            $"{statistics.TotalBooksCompleted} of {statistics.AnnualGoal} books completed";

        GoalPercentageLabel.Text =
            $"{statistics.GoalProgress:F1}%";

        GoalProgressBar.Progress =
            Math.Clamp(statistics.GoalProgress / 100, 0, 1);

        AnnualGoalEntry.Text =
            statistics.AnnualGoal.ToString();

        AverageRatingLabel.Text =
            statistics.AverageRating > 0
                ? $"{statistics.AverageRating:F1} / 5"
                : "No ratings yet";

        MonthlyStatisticsLayout.Children.Clear();

        foreach (var month in statistics.MonthlyCompletedBooks)
        {
            MonthlyStatisticsLayout.Children.Add(
                new Label { Text = $"{month.Key}: {month.Value} books" }
            );
        }

        AuthorStatisticsLayout.Children.Clear();

        var sortedAuthors = statistics.BooksByAuthor
            .OrderByDescending(author => author.Value)
            .Take(10);

        foreach (var author in sortedAuthors)
        {
            AuthorStatisticsLayout.Children.Add(
                new Label { Text = $"{author.Key}: {author.Value} books" }
            );
        }

        if (!statistics.BooksByAuthor.Any())
        {
            AuthorStatisticsLayout.Children.Add(
                new Label { Text = "No completed books yet." }
            );
        }
    }

    private async void OnSaveGoalClicked(object? sender, EventArgs e)
    {
        if (!int.TryParse(AnnualGoalEntry.Text, out int goal) ||
            goal <= 0 ||
            goal > 1000)
        {
            await DisplayAlertAsync(
                "Invalid Goal",
                "Please enter a reading goal between 1 and 1000 books.",
                "OK"
            );

            return;
        }

        App.CurrentData.AnnualReadingGoal = goal;

        await App.SaveCurrentDataAsync();

        LoadStatistics();

        await DisplayAlertAsync(
            "Goal Saved",
            "Your annual reading goal has been saved.",
            "OK"
        );
    }

    private void OnRefreshClicked(object? sender, EventArgs e)
    {
        LoadStatistics();
    }
}
