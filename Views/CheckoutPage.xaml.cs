using PizzeriaApp.Helpers;
using PizzeriaApp.ViewModels;

namespace PizzeriaApp.Views;

public partial class CheckoutPage : ContentPage
{
    public CheckoutPage()
    {
        InitializeComponent();
        BindingContext = ServiceHelper.GetService<CheckoutViewModel>();
    }
}
