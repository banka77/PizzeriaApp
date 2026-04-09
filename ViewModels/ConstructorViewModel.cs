using System.Collections.ObjectModel;
using PizzeriaApp.Models;
using PizzeriaApp.Services;

namespace PizzeriaApp.ViewModels;

public class ConstructorViewModel : BaseViewModel
{
    private readonly DataService _dataService;
    private readonly CartService _cartService;
    private readonly NavigationService _navigationService;

    private Pizza _selectedPizza = new();
    private PizzaSize? _selectedSize;
    private int _quantity = 1;
    private decimal _currentPrice;

    public Pizza SelectedPizza
    {
        get => _selectedPizza;
        set => SetProperty(ref _selectedPizza, value);
    }

    public ObservableCollection<PizzaSize> Sizes { get; } = new();
    public ObservableCollection<Ingredient> Ingredients { get; } = new();

    public PizzaSize? SelectedSize
    {
        get => _selectedSize;
        set
        {
            if (SetProperty(ref _selectedSize, value))
                RecalculatePrice();
        }
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            var validated = value < 1 ? 1 : value;
            if (SetProperty(ref _quantity, validated))
                RecalculatePrice();
        }
    }

    public decimal CurrentPrice
    {
        get => _currentPrice;
        set
        {
            if (SetProperty(ref _currentPrice, value))
                OnPropertyChanged(nameof(CurrentPriceText));
        }
    }

    public string CurrentPriceText => $"Текущая цена: {CurrentPrice:0} ₽";

    public Command<Ingredient> ToggleIngredientCommand { get; }
    public Command AddToCartCommand { get; }

    public ConstructorViewModel(DataService dataService, CartService cartService, NavigationService navigationService)
    {
        _dataService = dataService;
        _cartService = cartService;
        _navigationService = navigationService;

        ToggleIngredientCommand = new Command<Ingredient>(ingredient =>
        {
            if (ingredient is null)
                return;

            ingredient.IsSelected = !ingredient.IsSelected;
            RecalculatePrice();
        });

        AddToCartCommand = new Command(async () => await AddToCartAsync());
    }

    public void LoadPizza(int pizzaId)
    {
        var pizza = _dataService.GetPizzaById(pizzaId);
        if (pizza is null)
            return;

        SelectedPizza = pizza;

        Sizes.Clear();
        foreach (var size in _dataService.GetSizes())
            Sizes.Add(size);

        Ingredients.Clear();
        foreach (var ingredient in _dataService.GetIngredients())
            Ingredients.Add(ingredient);

        SelectedSize = Sizes.FirstOrDefault();
        Quantity = 1;
        RecalculatePrice();
    }

    private void RecalculatePrice()
    {
        if (SelectedPizza is null || SelectedSize is null)
        {
            CurrentPrice = 0;
            return;
        }

        var ingredientsSum = Ingredients.Where(i => i.IsSelected).Sum(i => i.Price);
        CurrentPrice = ((SelectedPizza.BasePrice * SelectedSize.Multiplier) + ingredientsSum) * Quantity;
    }

    private async Task AddToCartAsync()
    {
        if (SelectedPizza is null || SelectedSize is null)
            return;

        if (Quantity < 1)
        {
            await Shell.Current.DisplayAlert("Ошибка", "Количество не может быть меньше 1.", "OK");
            return;
        }

        var item = new CartItem
        {
            Pizza = SelectedPizza,
            Size = new PizzaSize { Size = SelectedSize.Size, Multiplier = SelectedSize.Multiplier },
            Quantity = Quantity,
            SelectedIngredients = new ObservableCollection<Ingredient>(
                Ingredients
                    .Where(i => i.IsSelected)
                    .Select(i => i.Clone()))
        };

        _cartService.AddItem(item);
        await _navigationService.GoToMenuAsync();
    }
}
