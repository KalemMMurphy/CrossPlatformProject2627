using System;
using System.Collections.Generic;
using System.Text;


using ReadingTracker.Models;

namespace ReadingTracker.Services;

public class ReadingStreakService
{
    public ReadingStreak CalculateStreak()
    {
        // Get unique completion dates, newest first.
        List<DateTime> readingDates = App.CurrentData.Library
            .Where(book =>
                book.ReadingStatus == "Completed" &&
                book.DateCompleted.HasValue)
            .Select(book => book.DateCompleted!.Value.Date)
            .Distinct()
            .OrderByDescending(date => date)
            .ToList();

        if (readingDates.Count == 0)
        {
            return new ReadingStreak();
        }

        int longestStreak = 1;
        int currentSequence = 1;

        // Calculate the longest sequence of consecutive completion days.
        for (int i = 1; i < readingDates.Count; i++)
        {
            if ((readingDates[i - 1] - readingDates[i]).Days == 1)
            {
                currentSequence++;
                longestStreak = Math.Max(
                    longestStreak,
                    currentSequence);
            }
            else
            {
                currentSequence = 1;
            }
        }

        // A current streak is active if the latest completion
        // was today or yesterday.
        DateTime today = DateTime.Today;
        DateTime lastReadingDate = readingDates[0];

        int activeStreak = 0;

        if ((today - lastReadingDate).Days <= 1)
        {
            activeStreak = 1;

            for (int i = 1; i < readingDates.Count; i++)
            {
                if ((readingDates[i - 1] - readingDates[i]).Days == 1)
                {
                    activeStreak++;
                }
                else
                {
                    break;
                }
            }
        }

        return new ReadingStreak
        {
            CurrentStreak = activeStreak,
            LongestStreak = longestStreak,
            LastReadingDate = lastReadingDate
        };
    }
}

