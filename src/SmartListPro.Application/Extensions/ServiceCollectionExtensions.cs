using Microsoft.Extensions.DependencyInjection;
using SmartListPro.Application.Interfaces;
using SmartListPro.Application.Services;
using SmartListPro.Application.ViewModels;

namespace SmartListPro.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        // Services
        services.AddSingleton<ShoppingListService>();

        // ViewModels
        services.AddTransient<MainViewModel>();
        services.AddTransient<ShoppingListDetailViewModel>();
        services.AddTransient<AddItemViewModel>();
        services.AddTransient<ProfileViewModel>();
        services.AddTransient<BudgetViewModel>();

        return services;
    }
}
