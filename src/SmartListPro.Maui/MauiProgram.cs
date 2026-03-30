using CommunityToolkit.Maui;
using Microsoft.Extensions.DependencyInjection;
using SmartListPro.Application.Extensions;
using SmartListPro.Application.Interfaces;
using SmartListPro.Infrastructure.Data;
using SmartListPro.Infrastructure.Repositories;
using SmartListPro.Infrastructure.Services;
using SmartListPro.Domain.Interfaces;

namespace SmartListPro.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
            });

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "smartlistpro.db3");
        builder.Services.AddSingleton(new AppDbContext(dbPath));

        // Repositories
        builder.Services.AddSingleton<IShoppingListRepository, ShoppingListRepository>();
        builder.Services.AddSingleton<IGroceryItemRepository, GroceryItemRepository>();

        // Infrastructure Services
        builder.Services.AddSingleton<IShareService, ShareService>();
        builder.Services.AddSingleton<IBiometricService, BiometricService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();

        // Application Services & ViewModels
        builder.Services.RegisterApplicationServices();

        return builder.Build();
    }
}
