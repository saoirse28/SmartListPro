namespace SmartListPro.Application.DTOs;

public class GroceryItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal Amount { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Remarks { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public bool IsPurchased { get; set; }
    public int ShoppingListId { get; set; }
    public decimal LineTotal => Amount * Quantity;
    public string FormattedAmount => $"${Amount:F2}";
    public string FormattedLineTotal => $"${LineTotal:F2}";
    public bool IsExpiringSoon => ExpiryDate.HasValue && ExpiryDate.Value <= DateTime.UtcNow.AddDays(3) && ExpiryDate.Value >= DateTime.UtcNow;
    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.UtcNow;
    public string ExpiryDateDisplay => ExpiryDate?.ToString("MMM dd, yyyy") ?? "No expiry";
}
