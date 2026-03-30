namespace SmartListPro.Application.DTOs;

public class ShoppingListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<GroceryItemDto> Items { get; set; } = new();
    
    public decimal TotalAmount => Items.Sum(i => i.Amount * i.Quantity);
    public decimal RemainingBudget => Budget - TotalAmount;
    public int PurchasedCount => Items.Count(i => i.IsPurchased);
    public int TotalCount => Items.Count;
    public string FormattedTotal => $"${TotalAmount:F2}";
    public string FormattedBudget => $"${Budget:F2}";
    public string FormattedRemaining => $"${RemainingBudget:F2}";
    public double BudgetProgress => Budget > 0 ? (double)(TotalAmount / Budget) : 0;
    public bool IsOverBudget => TotalAmount > Budget && Budget > 0;
    public string StatusText => $"{PurchasedCount}/{TotalCount} items";
    public string CreatedDateDisplay => CreatedAt.ToString("MMM dd, yyyy");
}
