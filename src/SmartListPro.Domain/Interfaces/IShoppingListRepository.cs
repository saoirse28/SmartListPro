using SmartListPro.Domain.Entities;

namespace SmartListPro.Domain.Interfaces;

public interface IShoppingListRepository
{
    Task<List<ShoppingList>> GetAllAsync();
    Task<ShoppingList?> GetByIdAsync(int id);
    Task<ShoppingList> AddAsync(ShoppingList list);
    Task UpdateAsync(ShoppingList list);
    Task DeleteAsync(int id);
}
