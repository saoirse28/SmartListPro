using SmartListPro.Application.DTOs;
using SmartListPro.Domain.Entities;
using SmartListPro.Domain.Interfaces;

namespace SmartListPro.Application.Services;

public class ShoppingListService
{
    private readonly IShoppingListRepository _listRepository;
    private readonly IGroceryItemRepository _itemRepository;

    public ShoppingListService(
        IShoppingListRepository listRepository,
        IGroceryItemRepository itemRepository)
    {
        _listRepository = listRepository;
        _itemRepository = itemRepository;
    }

    public async Task<List<ShoppingListDto>> GetAllListsAsync()
    {
        var lists = await _listRepository.GetAllAsync();
        var dtos = new List<ShoppingListDto>();

        foreach (var list in lists)
        {
            var items = await _itemRepository.GetByListIdAsync(list.Id);
            list.Items = items;
            dtos.Add(MapToDto(list));
        }

        return dtos;
    }

    public async Task<ShoppingListDto?> GetListByIdAsync(int id)
    {
        var list = await _listRepository.GetByIdAsync(id);
        if (list == null) return null;

        var items = await _itemRepository.GetByListIdAsync(id);
        list.Items = items;
        return MapToDto(list);
    }

    public async Task<ShoppingListDto> CreateListAsync(string name, decimal budget = 0)
    {
        var list = new ShoppingList
        {
            Name = name,
            Budget = budget,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _listRepository.AddAsync(list);
        return MapToDto(created);
    }

    public async Task UpdateListAsync(ShoppingListDto dto)
    {
        var list = await _listRepository.GetByIdAsync(dto.Id);
        if (list == null) return;

        list.Name = dto.Name;
        list.Budget = dto.Budget;
        list.UpdatedAt = DateTime.UtcNow;

        await _listRepository.UpdateAsync(list);
    }

    public async Task DeleteListAsync(int id)
    {
        await _itemRepository.DeleteByListIdAsync(id);
        await _listRepository.DeleteAsync(id);
    }

    public async Task<GroceryItemDto> AddItemToListAsync(GroceryItemDto itemDto)
    {
        var item = MapToEntity(itemDto);
        item.CreatedAt = DateTime.UtcNow;
        item.UpdatedAt = DateTime.UtcNow;

        var created = await _itemRepository.AddAsync(item);
        return MapToItemDto(created);
    }

    public async Task UpdateItemAsync(GroceryItemDto itemDto)
    {
        var item = await _itemRepository.GetByIdAsync(itemDto.Id);
        if (item == null) return;

        item.Name = itemDto.Name;
        item.Quantity = itemDto.Quantity;
        item.Amount = itemDto.Amount;
        item.ExpiryDate = itemDto.ExpiryDate;
        item.Remarks = itemDto.Remarks;
        item.Category = itemDto.Category;
        item.IsPurchased = itemDto.IsPurchased;
        item.UpdatedAt = DateTime.UtcNow;

        await _itemRepository.UpdateAsync(item);
    }

    public async Task DeleteItemAsync(int id)
    {
        await _itemRepository.DeleteAsync(id);
    }

    public async Task ToggleItemPurchasedAsync(int itemId)
    {
        var item = await _itemRepository.GetByIdAsync(itemId);
        if (item == null) return;

        item.IsPurchased = !item.IsPurchased;
        item.UpdatedAt = DateTime.UtcNow;
        await _itemRepository.UpdateAsync(item);
    }

    public string FormatListForSharing(ShoppingListDto list)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"🛒 {list.Name}");
        if (list.Budget > 0)
        {
            sb.AppendLine($"Budget: {list.FormattedBudget} | Spent: {list.FormattedTotal} | Remaining: {list.FormattedRemaining}");
        }
        sb.AppendLine();

        foreach (var item in list.Items)
        {
            var checkmark = item.IsPurchased ? "✅" : "⬜";
            sb.AppendLine($"{checkmark} {item.Name} x{item.Quantity} - {item.FormattedLineTotal}");
            if (!string.IsNullOrWhiteSpace(item.Remarks))
                sb.AppendLine($"   📝 {item.Remarks}");
        }

        sb.AppendLine();
        sb.AppendLine($"Total: {list.FormattedTotal} ({list.StatusText})");
        return sb.ToString();
    }

    private static ShoppingListDto MapToDto(ShoppingList list)
    {
        return new ShoppingListDto
        {
            Id = list.Id,
            Name = list.Name,
            Budget = list.Budget,
            CreatedAt = list.CreatedAt,
            UpdatedAt = list.UpdatedAt,
            Items = list.Items.Select(MapToItemDto).ToList()
        };
    }

    private static GroceryItemDto MapToItemDto(GroceryItem item)
    {
        return new GroceryItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Quantity = item.Quantity,
            Amount = item.Amount,
            ExpiryDate = item.ExpiryDate,
            Remarks = item.Remarks,
            Category = item.Category,
            IsPurchased = item.IsPurchased,
            ShoppingListId = item.ShoppingListId
        };
    }

    private static GroceryItem MapToEntity(GroceryItemDto dto)
    {
        return new GroceryItem
        {
            Id = dto.Id,
            Name = dto.Name,
            Quantity = dto.Quantity,
            Amount = dto.Amount,
            ExpiryDate = dto.ExpiryDate,
            Remarks = dto.Remarks,
            Category = dto.Category,
            IsPurchased = dto.IsPurchased,
            ShoppingListId = dto.ShoppingListId
        };
    }
}
