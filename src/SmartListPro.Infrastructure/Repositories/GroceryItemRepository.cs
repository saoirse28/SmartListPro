using SQLite;
using SmartListPro.Domain.Entities;
using SmartListPro.Domain.Interfaces;
using SmartListPro.Infrastructure.Data;

namespace SmartListPro.Infrastructure.Repositories;

public class GroceryItemRepository : IGroceryItemRepository
{
    private readonly SQLiteAsyncConnection _database;

    public GroceryItemRepository(AppDbContext context)
    {
        _database = context.Database;
    }

    public async Task<List<GroceryItem>> GetByListIdAsync(int listId)
    {
        return await _database.Table<GroceryItem>()
            .Where(i => i.ShoppingListId == listId)
            .OrderBy(i => i.IsPurchased)
            .ThenBy(i => i.Name)
            .ToListAsync();
    }

    public async Task<GroceryItem?> GetByIdAsync(int id)
    {
        return await _database.Table<GroceryItem>()
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<GroceryItem> AddAsync(GroceryItem item)
    {
        await _database.InsertAsync(item);
        return item;
    }

    public async Task UpdateAsync(GroceryItem item)
    {
        await _database.UpdateAsync(item);
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _database.Table<GroceryItem>()
            .FirstOrDefaultAsync(i => i.Id == id);
        if (item != null)
        {
            await _database.DeleteAsync(item);
        }
    }

    public async Task DeleteByListIdAsync(int listId)
    {
        var items = await _database.Table<GroceryItem>()
            .Where(i => i.ShoppingListId == listId)
            .ToListAsync();

        foreach (var item in items)
        {
            await _database.DeleteAsync(item);
        }
    }
}
