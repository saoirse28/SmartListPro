using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartListPro.Application.DTOs;
using SmartListPro.Application.Services;

namespace SmartListPro.Application.ViewModels;

[QueryProperty(nameof(ListId), "ListId")]
public partial class BudgetViewModel : BaseViewModel
{
    private readonly ShoppingListService _shoppingListService;

    [ObservableProperty]
    private int _listId;

    [ObservableProperty]
    private ShoppingListDto? _shoppingList;

    [ObservableProperty]
    private ObservableCollection<GroceryItemDto> _items = new();

    [ObservableProperty]
    private decimal _totalSpent;

    [ObservableProperty]
    private decimal _budgetAmount;

    [ObservableProperty]
    private decimal _remaining;

    [ObservableProperty]
    private double _progressPercent;

    [ObservableProperty]
    private bool _isOverBudget;

    [ObservableProperty]
    private string _formattedTotal = "$0.00";

    [ObservableProperty]
    private string _formattedBudget = "$0.00";

    [ObservableProperty]
    private string _formattedRemaining = "$0.00";

    public BudgetViewModel(ShoppingListService shoppingListService)
    {
        _shoppingListService = shoppingListService;
        Title = "Budget Tracker";
    }

    partial void OnListIdChanged(int value)
    {
        _ = LoadBudgetAsync();
    }

    [RelayCommand]
    private async Task LoadBudgetAsync()
    {
        if (IsBusy || ListId <= 0) return;

        try
        {
            IsBusy = true;
            ShoppingList = await _shoppingListService.GetListByIdAsync(ListId);

            if (ShoppingList != null)
            {
                Items = new ObservableCollection<GroceryItemDto>(ShoppingList.Items);
                BudgetAmount = ShoppingList.Budget;
                TotalSpent = Items.Sum(i => i.Amount * i.Quantity);
                Remaining = BudgetAmount - TotalSpent;
                ProgressPercent = BudgetAmount > 0 ? Math.Min((double)(TotalSpent / BudgetAmount) * 100, 100) : 0;
                IsOverBudget = TotalSpent > BudgetAmount && BudgetAmount > 0;

                FormattedTotal = $"${TotalSpent:F2}";
                FormattedBudget = $"${BudgetAmount:F2}";
                FormattedRemaining = $"${Remaining:F2}";
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
