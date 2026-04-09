using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PizzeriaApp.Models;

public class CartItem : INotifyPropertyChanged
{
    private int _quantity = 1;

    public Pizza Pizza { get; set; } = new();
    public PizzaSize Size { get; set; } = new();
    public ObservableCollection<Ingredient> SelectedIngredients { get; set; } = new();

    public int Quantity
    {
        get => _quantity;
        set
        {
            var validated = value < 1 ? 1 : value;
            if (_quantity == validated)
                return;

            _quantity = validated;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TotalPrice));
            OnPropertyChanged(nameof(TotalPriceText));
            OnPropertyChanged(nameof(IngredientsText));
        }
    }

    public decimal UnitPrice => (Pizza.BasePrice * Size.Multiplier) + SelectedIngredients.Sum(i => i.Price);
    public decimal TotalPrice => UnitPrice * Quantity;

    public string IngredientsText => SelectedIngredients.Any()
        ? $"+ {string.Join(", ", SelectedIngredients.Select(i => i.Name))}"
        : "Без дополнительных ингредиентов";

    public string TotalPriceText => $"{TotalPrice:0} ₽";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}