using PizzeriaApp.Helpers;

namespace PizzeriaApp.Views;

public partial class MenuPage : ContentPage
{
    public MenuPage()
    {
        InitializeComponent();
        BindingContext = ServiceHelper.GetService<PizzeriaApp.ViewModels.MenuViewModel>();
    }
}
