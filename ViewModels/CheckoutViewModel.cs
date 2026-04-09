using System.Collections.ObjectModel;
using System.Linq;
using PizzeriaApp.Models;
using PizzeriaApp.Services;

namespace PizzeriaApp.ViewModels;

public class CheckoutViewModel : BaseViewModel
{
    private readonly CartService _cartService;
    private readonly NavigationService _navigationService;
    private readonly OrderStorageService _orderStorageService;

    private string _customerName = string.Empty;
    private string _customerPhone = string.Empty;
    private string _deliveryAddress = string.Empty;

    public string CustomerName
    {
        get => _customerName;
        set => SetProperty(ref _customerName, value);
    }

    public string CustomerPhone
    {
        get => _customerPhone;
        set => SetProperty(ref _customerPhone, value);
    }

    public string DeliveryAddress
    {
        get => _deliveryAddress;
        set => SetProperty(ref _deliveryAddress, value);
    }

    public string TotalAmountText => $"Сумма заказа: {_cartService.TotalAmount:0} ₽";
    public Command SubmitOrderCommand { get; }

    public CheckoutViewModel(
        CartService cartService,
        NavigationService navigationService,
        OrderStorageService orderStorageService)
    {
        _cartService = cartService;
        _navigationService = navigationService;
        _orderStorageService = orderStorageService;

        SubmitOrderCommand = new Command(async () => await SubmitOrderAsync());
        _cartService.PropertyChanged += (_, __) => OnPropertyChanged(nameof(TotalAmountText));
    }

    private async Task SubmitOrderAsync()
    {
        if (_cartService.IsEmpty)
        {
            await Shell.Current.DisplayAlert("Корзина", "Корзина пуста.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(CustomerName) ||
            string.IsNullOrWhiteSpace(CustomerPhone) ||
            string.IsNullOrWhiteSpace(DeliveryAddress))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Заполните имя, телефон и адрес доставки.", "OK");
            return;
        }

        var order = new Order
        {
            Id = $"ORD-{DateTime.Now:yyyyMMddHHmmss}",
            OrderDate = DateTime.Now,
            CustomerName = CustomerName,
            CustomerPhone = CustomerPhone,
            DeliveryAddress = DeliveryAddress,
            TotalAmount = _cartService.TotalAmount,
            Items = _cartService.Items.Select(item => new CartItem
            {
                Pizza = new Pizza
                {
                    Id = item.Pizza.Id,
                    Name = item.Pizza.Name,
                    Description = item.Pizza.Description,
                    BasePrice = item.Pizza.BasePrice,
                    ImageUrl = item.Pizza.ImageUrl
                },
                Size = new PizzaSize
                {
                    Size = item.Size.Size,
                    Multiplier = item.Size.Multiplier
                },
                SelectedIngredients = new ObservableCollection<Ingredient>(
                    item.SelectedIngredients.Select(ingredient => new Ingredient
                    {
                        Id = ingredient.Id,
                        Name = ingredient.Name,
                        Price = ingredient.Price,
                        IsSelected = ingredient.IsSelected
                    })),
                Quantity = item.Quantity
            }).ToList()
        };

        try
        {
            await _orderStorageService.SaveOrderAsync(order);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert(
                "Ошибка",
                $"Не удалось сохранить заказ в JSON.\n{ex.Message}",
                "OK");
            return;
        }

        await Shell.Current.DisplayAlert(
            "Заказ оформлен",
            $"Номер заказа: {order.Id}\nСумма: {order.TotalAmount:0} ₽",
            "OK");

        _cartService.Clear();
        CustomerName = string.Empty;
        CustomerPhone = string.Empty;
        DeliveryAddress = string.Empty;

        await _navigationService.GoToMenuAsync();
    }
}