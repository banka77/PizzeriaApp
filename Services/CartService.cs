using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PizzeriaApp.Models;

namespace PizzeriaApp.Services;

public class CartService : INotifyPropertyChanged
{
    public ObservableCollection<CartItem> Items { get; } = new();

    public int TotalItemsCount => Items.Sum(i => i.Quantity);
    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
    public bool IsEmpty => Items.Count == 0;

    public event PropertyChangedEventHandler? PropertyChanged;

    public CartService()
    {
        Items.CollectionChanged += (_, e) =>
        {
            if (e.NewItems is not null)
            {
                foreach (CartItem item in e.NewItems)
                    item.PropertyChanged += CartItemChanged;
            }

            if (e.OldItems is not null)
            {
                foreach (CartItem item in e.OldItems)
                    item.PropertyChanged -= CartItemChanged;
            }

            NotifyStateChanged();
        };
    }

    public void AddItem(CartItem item)
    {
        Items.Add(item);
        NotifyStateChanged();
    }

    public void RemoveItem(CartItem item)
    {
        if (Items.Contains(item))
        {
            Items.Remove(item);
            NotifyStateChanged();
        }
    }

    public void Clear()
    {
        foreach (var item in Items)
            item.PropertyChanged -= CartItemChanged;

        Items.Clear();
        NotifyStateChanged();
    }

    private void CartItemChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CartItem.Quantity) || e.PropertyName == nameof(CartItem.TotalPrice))
            NotifyStateChanged();
    }

    private void NotifyStateChanged()
    {
        OnPropertyChanged(nameof(TotalItemsCount));
        OnPropertyChanged(nameof(TotalAmount));
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(Items));
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}