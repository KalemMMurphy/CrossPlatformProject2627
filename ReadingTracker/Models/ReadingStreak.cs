using System;
using System.Collections.Generic;
using System.Text;


namespace ReadingTracker.Models;

public class ReadingStreak
{
    public int CurrentStreak { get; set; }

    public int LongestStreak { get; set; }

    public DateTime? LastReadingDate { get; set; }
}

