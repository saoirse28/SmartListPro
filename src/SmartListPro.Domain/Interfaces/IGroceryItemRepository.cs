using SmartListPro.Domain.Entities;

namespace SmartListPro.Domain.Interfaces;

public interface IGroceryItemRepository
{
    Task<List<GroceryItem>> GetByListIdAsync(int listId);
    Task<GroceryItem?> GetByIdAsync(int id);
    Task<GroceryItem> AddAsync(GroceryItem item);
    Task UpdateAsync(GroceryItem item);
    Task DeleteAsync(int id);
    Task DeleteByListIdAsync(int listId);
}
