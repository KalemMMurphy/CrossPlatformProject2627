
using System.Globalization;
using Microsoft.Maui.Controls;

namespace ReadingTracker.Converters;

public class PercentageToProgressConverter : IValueConverter
{
    // Converts a percentage from 0-100 into a ProgressBar value from 0-1.
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is double percentage)
        {
            return Math.Clamp(percentage / 100.0, 0.0, 1.0);
        }

        return 0.0;
    }

    // Converting the ProgressBar value back is not required.
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

