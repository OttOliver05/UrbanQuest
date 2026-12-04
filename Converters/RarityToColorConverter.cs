using System.Globalization;

namespace UrbanQuest.Converters;

public class RarityToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string? rarity = value as string;
        if (rarity == "Rare") return Colors.Blue;
        if (rarity == "Epic") return Colors.Purple;
        if (rarity == "Legendary") return Colors.Orange;
        return Colors.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
