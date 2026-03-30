using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartListPro.Application.DTOs;
using SmartListPro.Application.Interfaces;
using SmartListPro.Application.Services;

namespace SmartListPro.Application.ViewModels;

[QueryProperty(nameof(ListId), "ListId")]
public partial class ShoppingListDetailViewModel : BaseViewModel
{
    private readonly ShoppingListService _shoppingListService;
    private readonly INavigationService _navigationService;
    private readonly IShareService _shareService;

    [ObservableProperty]
    private int _listId;

    [ObservableProperty]
    private ShoppingListDto? _shoppingList;

    [ObservableProperty]
    private ObservableCollection<GroceryItemDto> _items = new();

    [ObservableProperty]
    private string _formattedTotal = "$0.00";

    [ObservableProperty]
    private string _formattedRemaining = "$0.00";

    [ObservableProperty]
    private double _budgetProgress;

    [ObservableProperty]
    private bool _isOverBudget;

    public ShoppingListDetailViewModel(
        ShoppingListService shoppingListService,
        INavigationService navigationService,
        IShareService shareService)
    {
        _shoppingListService = shoppingListService;
        _navigationService = navigationService;
        _shareService = shareService;
    }

    partial void OnListIdChanged(int value)
    {
        _ = LoadListAsync();
    }

    [RelayCommand]
    private async Task LoadListAsync()
    {
        if (IsBusy || ListId <= 0) return;

        try
        {
            IsBusy = true;
            ShoppingList = await _shoppingListService.GetListByIdAsync(ListId);

            if (ShoppingList != null)
            {
                Title = ShoppingList.Name;
                Items = new ObservableCollection<GroceryItemDto>(ShoppingList.Items);
                UpdateBudgetInfo();
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddItemAsync()
    {
        var parameters = new Dictionary<string, object>
        {
            { "ListId", ListId }
        };
        await _navigationService.NavigateToAsync("AddItemPage", parameters);
    }

    [RelayCommand]
    private async Task EditItemAsync(GroceryItemDto? item)
    {
        if (item == null) return;

        var parameters = new Dictionary<string, object>
        {
            { "ListId", ListId },
            { "ItemId", item.Id }
        };
        await _navigationService.NavigateToAsync("AddItemPage", parameters);
    }

    [RelayCommand]
    private async Task DeleteItemAsync(GroceryItemDto? item)
    {
        if (item == null) return;

        await _shoppingListService.DeleteItemAsync(item.Id);
        Items.Remove(item);
        UpdateBudgetInfo();
    }

    [RelayCommand]
    private async Task TogglePurchasedAsync(GroceryItemDto? item)
    {
        if (item == null) return;

        await _shoppingListService.ToggleItemPurchasedAsync(item.Id);
        item.IsPurchased = !item.IsPurchased;

        var index = Items.IndexOf(item);
        if (index >= 0)
        {
            Items[index] = item;
        }
        UpdateBudgetInfo();
    }

    [RelayCommand]
    private async Task ShareAsync()
    {
        if (ShoppingList == null) return;

        var formatted = _shoppingListService.FormatListForSharing(ShoppingList);
        await _shareService.ShareShoppingListAsync(ShoppingList.Name, formatted);
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await _navigationService.GoBackAsync();
    }

    public async Task RefreshAsync()
    {
        await LoadListAsync();
    }

    private void UpdateBudgetInfo()
    {
        if (ShoppingList == null) return;

        var total = Items.Sum(i => i.Amount * i.Quantity);
        FormattedTotal = $"${total:F2}";

        if (ShoppingList.Budget > 0)
        {
            var remaining = ShoppingList.Budget - total;
            FormattedRemaining = $"${remaining:F2}";
            BudgetProgress = Math.Min((double)(total / ShoppingList.Budget), 1.0);
            IsOverBudget = total > ShoppingList.Budget;
        }
        else
        {
            FormattedRemaining = "No budget set";
            BudgetProgress = 0;
            IsOverBudget = false;
        }
    }
}
