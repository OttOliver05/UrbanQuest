using System.Globalization;

namespace UrbanQuest.Converters;


public class StringNotEmptyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool notEmpty = !string.IsNullOrWhiteSpace(value as string);
        return (parameter as string) == "invert" ? !notEmpty : notEmpty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}