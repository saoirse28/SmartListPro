namespace SmartListPro.Maui.Helpers;

public static class DateTimeHelper
{
    public static string FormatRelativeDate(DateTime date)
    {
        var diff = DateTime.UtcNow - date;

        if (diff.TotalMinutes < 1) return "Just now";
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}m ago";
        if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}h ago";
        if (diff.TotalDays < 7) return $"{(int)diff.TotalDays}d ago";
        if (diff.TotalDays < 30) return $"{(int)(diff.TotalDays / 7)}w ago";

        return date.ToString("MMM dd, yyyy");
    }

    public static string FormatCurrency(decimal amount, string currencySymbol = "$")
    {
        return $"{currencySymbol}{amount:F2}";
    }

    public static bool IsExpiringSoon(DateTime? expiryDate, int daysThreshold = 3)
    {
        if (!expiryDate.HasValue) return false;
        var daysUntilExpiry = (expiryDate.Value - DateTime.UtcNow).TotalDays;
        return daysUntilExpiry >= 0 && daysUntilExpiry <= daysThreshold;
    }

    public static bool IsExpired(DateTime? expiryDate)
    {
        return expiryDate.HasValue && expiryDate.Value < DateTime.UtcNow;
    }

    public static string GetExpiryStatus(DateTime? expiryDate)
    {
        if (!expiryDate.HasValue) return "No expiry";

        if (IsExpired(expiryDate))
            return "Expired!";

        var daysUntil = (expiryDate.Value - DateTime.UtcNow).TotalDays;

        if (daysUntil <= 1)
            return "Expires today!";
        if (daysUntil <= 3)
            return $"Expires in {(int)daysUntil} days";
        if (daysUntil <= 7)
            return $"Expires in {(int)daysUntil} days";

        return expiryDate.Value.ToString("MMM dd, yyyy");
    }

    public static Color GetExpiryColor(DateTime? expiryDate)
    {
        if (IsExpired(expiryDate))
            return Color.FromArgb("#F44336"); // Red

        if (IsExpiringSoon(expiryDate))
            return Color.FromArgb("#FF9800"); // Amber

        return Color.FromArgb("#9E9E9E"); // Gray
    }
}
