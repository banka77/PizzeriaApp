using System.Collections.ObjectModel;
using PizzeriaApp.Models;
using PizzeriaApp.Services;

namespace PizzeriaApp.ViewModels;

public class CartViewModel : BaseViewModel
{
    private readonly CartService _cartService;
    private readonly NavigationService _navigationService;

    public ObservableCollection<CartItem> Items => _cartService.Items;
    public Command<CartItem> RemoveItemCommand { get; }
    public Command CheckoutCommand { get; }

    public string TotalAmountText => $"Итого: {_cartService.TotalAmount:0} ₽";
    public bool CanCheckout => !_cartService.IsEmpty;
    public bool IsEmpty => _cartService.IsEmpty;

    public CartViewModel(CartService cartService, NavigationService navigationService)
    {
        _cartService = cartService;
        _navigationService = navigationService;

        RemoveItemCommand = new Command<CartItem>(item =>
        {
            if (item is not null)
                _cartService.RemoveItem(item);
        });

        CheckoutCommand = new Command(async () =>
        {
            if (_cartService.IsEmpty)
            {
                await Shell.Current.DisplayAlert("Корзина", "Корзина пуста.", "OK");
                return;
            }

            await _navigationService.GoToCheckoutAsync();
        });

        _cartService.PropertyChanged += (_, __) => Refresh();
    }

    public void Refresh()
    {
        OnPropertyChanged(nameof(Items));
        OnPropertyChanged(nameof(TotalAmountText));
        OnPropertyChanged(nameof(CanCheckout));
        OnPropertyChanged(nameof(IsEmpty));
    }
}
