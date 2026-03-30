namespace SmartListPro.Application.Interfaces;

public interface IShareService
{
    Task ShareTextAsync(string title, string text);
    Task ShareShoppingListAsync(string listName, string formattedList);
}
