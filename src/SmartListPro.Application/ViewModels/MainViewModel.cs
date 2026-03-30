using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartListPro.Application.DTOs;
using SmartListPro.Application.Interfaces;
using SmartListPro.Application.Services;

namespace SmartListPro.Application.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly ShoppingListService _shoppingListService;
    private readonly INavigationService _navigationService;
    private readonly IShareService _shareService;

    [ObservableProperty]
    private ObservableCollection<ShoppingListDto> _shoppingLists = new();

    [ObservableProperty]
    private string _newListName = string.Empty;

    [ObservableProperty]
    private string _newListBudget = string.Empty;

    public MainViewModel(
        ShoppingListService shoppingListService,
        INavigationService navigationService,
        IShareService shareService)
    {
        _shoppingListService = shoppingListService;
        _navigationService = navigationService;
        _shareService = shareService;
        Title = "My Lists";
    }

    [RelayCommand]
    private async Task LoadListsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var lists = await _shoppingListService.GetAllListsAsync();
            ShoppingLists = new ObservableCollection<ShoppingListDto>(lists);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CreateListAsync()
    {
        if (string.IsNullOrWhiteSpace(NewListName)) return;

        try
        {
            IsBusy = true;
            decimal.TryParse(NewListBudget, out var budget);
            var newList = await _shoppingListService.CreateListAsync(NewListName.Trim(), budget);
            ShoppingLists.Add(newList);

            NewListName = string.Empty;
            NewListBudget = string.Empty;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenListAsync(ShoppingListDto? list)
    {
        if (list == null) return;

        var parameters = new Dictionary<string, object>
        {
            { "ListId", list.Id }
        };

        await _navigationService.NavigateToAsync("ShoppingListDetailPage", parameters);
    }

    [RelayCommand]
    private async Task DeleteListAsync(ShoppingListDto? list)
    {
        if (list == null) return;

        await _shoppingListService.DeleteListAsync(list.Id);
        ShoppingLists.Remove(list);
    }

    [RelayCommand]
    private async Task ShareListAsync(ShoppingListDto? list)
    {
        if (list == null) return;

        var fullList = await _shoppingListService.GetListByIdAsync(list.Id);
        if (fullList == null) return;

        var formatted = _shoppingListService.FormatListForSharing(fullList);
        await _shareService.ShareShoppingListAsync(fullList.Name, formatted);
    }

    [RelayCommand]
    private async Task OpenProfileAsync()
    {
        await _navigationService.NavigateToAsync("ProfilePage");
    }
}
