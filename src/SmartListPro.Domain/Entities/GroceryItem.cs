using SQLite;

namespace SmartListPro.Domain.Entities;

public class GroceryItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal Amount { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Remarks { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public bool IsPurchased { get; set; }
    public int ShoppingListId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
