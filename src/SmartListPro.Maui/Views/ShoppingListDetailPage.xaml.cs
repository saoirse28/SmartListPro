using SmartListPro.Application.ViewModels;

namespace SmartListPro.Maui.Views;

public partial class ShoppingListDetailPage : ContentPage
{
    private readonly ShoppingListDetailViewModel _viewModel;

    public ShoppingListDetailPage(ShoppingListDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel.ListId > 0)
        {
            _viewModel.LoadListCommand.Execute(null);
        }
    }
}
