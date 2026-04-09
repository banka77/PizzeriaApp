using PizzeriaApp.Helpers;
using PizzeriaApp.Services;
using PizzeriaApp.ViewModels;
using PizzeriaApp.Views;

namespace PizzeriaApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddSingleton<DataService>();
        builder.Services.AddSingleton<CartService>();
        builder.Services.AddSingleton<NavigationService>();
        builder.Services.AddSingleton<OrderStorageService>();

        builder.Services.AddTransient<MenuViewModel>();
        builder.Services.AddTransient<ConstructorViewModel>();
        builder.Services.AddTransient<CartViewModel>();
        builder.Services.AddTransient<CheckoutViewModel>();

        builder.Services.AddTransient<MenuPage>();
        builder.Services.AddTransient<ConstructorPage>();
        builder.Services.AddTransient<CartPage>();
        builder.Services.AddTransient<CheckoutPage>();

        var app = builder.Build();
        ServiceHelper.Initialize(app.Services);
        return app;
    }
}