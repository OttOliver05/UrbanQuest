using System.Globalization;

namespace UrbanQuest.Converters;

public class RatingToStarsConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        int stars = value == null ? 0 : (int)Math.Round(System.Convert.ToDouble(value));
        if (stars < 0) stars = 0;
        if (stars > 5) stars = 5;

        string result = string.Empty;
        for (int i = 0; i < stars; i++)
            result += "★";
        for (int i = stars; i < 5; i++)
            result += "☆";
        return result;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
