using SQLite;

namespace SmartListPro.Domain.Entities;

public class ShoppingList
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Ignore]
    public List<GroceryItem> Items { get; set; } = new();

    [Ignore]
    public decimal TotalAmount => Items.Sum(i => i.Amount * i.Quantity);

    [Ignore]
    public decimal RemainingBudget => Budget - TotalAmount;

    [Ignore]
    public int PurchasedCount => Items.Count(i => i.IsPurchased);

    [Ignore]
    public int TotalCount => Items.Count;
}
