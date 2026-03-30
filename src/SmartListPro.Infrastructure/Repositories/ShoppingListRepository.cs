using SQLite;
using SmartListPro.Domain.Entities;
using SmartListPro.Domain.Interfaces;
using SmartListPro.Infrastructure.Data;

namespace SmartListPro.Infrastructure.Repositories;

public class ShoppingListRepository : IShoppingListRepository
{
    private readonly SQLiteAsyncConnection _database;

    public ShoppingListRepository(AppDbContext context)
    {
        _database = context.Database;
    }

    public async Task<List<ShoppingList>> GetAllAsync()
    {
        return await _database.Table<ShoppingList>()
            .OrderByDescending(l => l.UpdatedAt)
            .ToListAsync();
    }

    public async Task<ShoppingList?> GetByIdAsync(int id)
    {
        return await _database.Table<ShoppingList>()
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<ShoppingList> AddAsync(ShoppingList list)
    {
        await _database.InsertAsync(list);
        return list;
    }

    public async Task UpdateAsync(ShoppingList list)
    {
        await _database.UpdateAsync(list);
    }

    public async Task DeleteAsync(int id)
    {
        var list = await _database.Table<ShoppingList>()
            .FirstOrDefaultAsync(l => l.Id == id);
        if (list != null)
        {
            await _database.DeleteAsync(list);
        }
    }
}
