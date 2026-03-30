using System.Globalization;

namespace SmartListPro.Maui.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue && parameter is string colors)
        {
            var parts = colors.Split('|');
            if (parts.Length == 2)
            {
                return boolValue ? Color.FromArgb(parts[0]) : Color.FromArgb(parts[1]);
            }
        }

        // Default: green if true, gray if false
        return value is true ? Color.FromArgb("#4CAF50") : Color.FromArgb("#9E9E9E");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
