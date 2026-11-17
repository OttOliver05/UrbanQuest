using System.Globalization;

namespace UrbanQuest.Converters;

public class RarityToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        (value as string) switch
        {
            "Rare" => Color.FromArgb("#2F80ED"),      // kék
            "Epic" => Color.FromArgb("#9B51E0"),      // lila
            "Legendary" => Color.FromArgb("#F2994A"), // arany
            _ => Color.FromArgb("#828282")            // szürke
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}