using SmartListPro.Application.Interfaces;

namespace SmartListPro.Infrastructure.Services;

public class ShareService : IShareService
{
    public async Task ShareTextAsync(string title, string text)
    {
        await Share.RequestAsync(new ShareTextRequest
        {
            Title = title,
            Text = text
        });
    }

    public async Task ShareShoppingListAsync(string listName, string formattedList)
    {
        await Share.RequestAsync(new ShareTextRequest
        {
            Title = $"Shopping List: {listName}",
            Text = formattedList
        });
    }
}
