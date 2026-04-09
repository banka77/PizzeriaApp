using System.Collections.ObjectModel;
using PizzeriaApp.Models;
using PizzeriaApp.Services;

namespace PizzeriaApp.ViewModels;

public class MenuViewModel : BaseViewModel
{
    private readonly DataService _dataService;
    private readonly NavigationService _navigationService;
    private readonly CartService _cartService;

    public ObservableCollection<Pizza> Pizzas { get; } = new();

    public Command<Pizza> OpenConstructorCommand { get; }
    public Command GoToCartCommand { get; }

    public string CartButtonText => $"Корзина ({_cartService.TotalItemsCount})";

    public MenuViewModel(DataService dataService, NavigationService navigationService, CartService cartService)
    {
        _dataService = dataService;
        _navigationService = navigationService;
        _cartService = cartService;

        foreach (var pizza in _dataService.GetPizzas())
            Pizzas.Add(pizza);

        OpenConstructorCommand = new Command<Pizza>(async pizza =>
        {
            if (pizza != null)
                await _navigationService.GoToConstructorAsync(pizza.Id);
        });

        GoToCartCommand = new Command(async () =>
        {
            await _navigationService.GoToCartAsync();
        });

        _cartService.PropertyChanged += (_, __) =>
        {
            OnPropertyChanged(nameof(CartButtonText));
        };
    }
}