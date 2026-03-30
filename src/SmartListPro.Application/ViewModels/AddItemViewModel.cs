using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartListPro.Application.DTOs;
using SmartListPro.Application.Interfaces;
using SmartListPro.Application.Services;

namespace SmartListPro.Application.ViewModels;

[QueryProperty(nameof(ListId), "ListId")]
[QueryProperty(nameof(ItemId), "ItemId")]
public partial class AddItemViewModel : BaseViewModel
{
    private readonly ShoppingListService _shoppingListService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private int _listId;

    [ObservableProperty]
    private int _itemId;

    [ObservableProperty]
    private string _itemName = string.Empty;

    [ObservableProperty]
    private string _quantity = "1";

    [ObservableProperty]
    private string _amount = "0";

    [ObservableProperty]
    private DateTime? _expiryDate;

    [ObservableProperty]
    private bool _hasExpiryDate;

    [ObservableProperty]
    private string _remarks = string.Empty;

    [ObservableProperty]
    private string _selectedCategory = "General";

    [ObservableProperty]
    private bool _isEditing;

    public ObservableCollection<string> Categories { get; } = new()
    {
        "General", "Produce", "Dairy", "Meat", "Bakery",
        "Beverages", "Snacks", "Frozen", "Household", "PersonalCare", "Other"
    };

    public AddItemViewModel(
        ShoppingListService shoppingListService,
        INavigationService navigationService)
    {
        _shoppingListService = shoppingListService;
        _navigationService = navigationService;
        Title = "Add Item";
    }

    partial void OnListIdChanged(int value)
    {
        _ = LoadItemIfEditingAsync();
    }

    partial void OnItemIdChanged(int value)
    {
        _ = LoadItemIfEditingAsync();
    }

    private async Task LoadItemIfEditingAsync()
    {
        if (ItemId <= 0 || ListId <= 0) return;

        try
        {
            IsBusy = true;
            var list = await _shoppingListService.GetListByIdAsync(ListId);
            var item = list?.Items.FirstOrDefault(i => i.Id == ItemId);

            if (item != null)
            {
                IsEditing = true;
                Title = "Edit Item";
                ItemName = item.Name;
                Quantity = item.Quantity.ToString();
                Amount = item.Amount.ToString("F2");
                ExpiryDate = item.ExpiryDate;
                HasExpiryDate = item.ExpiryDate.HasValue;
                Remarks = item.Remarks;
                SelectedCategory = item.Category;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveItemAsync()
    {
        if (string.IsNullOrWhiteSpace(ItemName)) return;

        if (!int.TryParse(Quantity, out var qty)) qty = 1;
        if (!decimal.TryParse(Amount, out var amt)) amt = 0;

        var dto = new GroceryItemDto
        {
            Id = ItemId,
            Name = ItemName.Trim(),
            Quantity = qty,
            Amount = amt,
            ExpiryDate = HasExpiryDate ? ExpiryDate : null,
            Remarks = Remarks?.Trim() ?? string.Empty,
            Category = SelectedCategory,
            ShoppingListId = ListId
        };

        try
        {
            IsBusy = true;

            if (IsEditing)
            {
                await _shoppingListService.UpdateItemAsync(dto);
            }
            else
            {
                await _shoppingListService.AddItemToListAsync(dto);
            }

            await _navigationService.GoBackAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await _navigationService.GoBackAsync();
    }
}
