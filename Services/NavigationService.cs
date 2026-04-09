using PizzeriaApp.Views;

namespace PizzeriaApp.Services;

public class NavigationService
{
    public Task GoToConstructorAsync(int pizzaId)
        => Shell.Current.GoToAsync($"{nameof(ConstructorPage)}?pizzaId={pizzaId}");

    public Task GoToCartAsync()
        => Shell.Current.GoToAsync(nameof(CartPage));

    public Task GoToCheckoutAsync()
        => Shell.Current.GoToAsync(nameof(CheckoutPage));

    public Task GoToMenuAsync()
        => Shell.Current.GoToAsync("//MenuPage");
}
