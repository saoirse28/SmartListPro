using System.Globalization;

namespace SmartListPro.Maui.Converters;

public class DecimalToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is decimal decimalValue)
        {
            return $"${decimalValue:F2}";
        }
        return "$0.00";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string stringValue)
        {
            var cleaned = stringValue.Replace("$", "").Trim();
            if (decimal.TryParse(cleaned, out var result))
            {
                return result;
            }
        }
        return 0m;
    }
}
