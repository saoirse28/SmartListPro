using System.Globalization;

namespace SmartListPro.Maui.Converters;

public class ExpiryDateColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime expiryDate)
        {
            var now = DateTime.UtcNow;
            if (expiryDate < now)
                return Color.FromArgb("#F44336"); // Expired - Red
            if (expiryDate <= now.AddDays(3))
                return Color.FromArgb("#FF9800"); // Expiring soon - Amber
            return Color.FromArgb("#9E9E9E"); // Normal - Gray
        }
        return Color.FromArgb("#9E9E9E");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
