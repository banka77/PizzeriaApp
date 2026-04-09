using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PizzeriaApp.Models;

public class Ingredient : INotifyPropertyChanged
{
    private bool _isSelected;

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
                return;

            _isSelected = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectionButtonText));
            OnPropertyChanged(nameof(PriceText));
        }
    }

    public string SelectionButtonText => IsSelected ? "Убрано" : "Добавить";
    public string PriceText => $"+{Price:0} ₽";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public Ingredient Clone()
    {
        return new Ingredient
        {
            Id = Id,
            Name = Name,
            Price = Price,
            IsSelected = IsSelected
        };
    }
}
