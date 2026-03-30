using SQLite;
using SmartListPro.Domain.Entities;

namespace SmartListPro.Infrastructure.Data;

public class AppDbContext
{
    private readonly SQLiteAsyncConnection _database;

    public AppDbContext(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        InitializeAsync().ConfigureAwait(false);
    }

    private async Task InitializeAsync()
    {
        await _database.CreateTableAsync<ShoppingList>();
        await _database.CreateTableAsync<GroceryItem>();
    }

    public SQLiteAsyncConnection Database => _database;
}
