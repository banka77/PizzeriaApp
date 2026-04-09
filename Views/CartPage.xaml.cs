using PizzeriaApp.Helpers;
using PizzeriaApp.ViewModels;

namespace PizzeriaApp.Views;

public partial class CartPage : ContentPage
{
    private readonly CartViewModel _viewModel;

    public CartPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<CartViewModel>();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
    }
}
