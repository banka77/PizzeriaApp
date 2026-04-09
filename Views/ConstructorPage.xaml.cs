using PizzeriaApp.Helpers;
using PizzeriaApp.ViewModels;

namespace PizzeriaApp.Views;

[QueryProperty(nameof(PizzaId), "pizzaId")]
public partial class ConstructorPage : ContentPage
{
    private readonly ConstructorViewModel _viewModel;
    private string _pizzaId = string.Empty;

    public string PizzaId
    {
        get => _pizzaId;
        set
        {
            _pizzaId = value;
            if (int.TryParse(value, out var id))
                _viewModel.LoadPizza(id);
        }
    }

    public ConstructorPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<ConstructorViewModel>();
        BindingContext = _viewModel;
    }
}
