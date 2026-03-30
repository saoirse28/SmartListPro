using SmartListPro.Maui.Views;

namespace SmartListPro.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        RegisterRoutes();
    }

    private void RegisterRoutes()
    {
        Routing.RegisterRoute("ShoppingListDetailPage", typeof(ShoppingListDetailPage));
        Routing.RegisterRoute("AddItemPage", typeof(AddItemPage));
        Routing.RegisterRoute("ProfilePage", typeof(ProfilePage));
    }
}
