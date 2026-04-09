namespace PizzeriaApp.Models;

public class PizzaSize
{
    public string Size { get; set; } = string.Empty;
    public decimal Multiplier { get; set; }

    public string DisplayText => $"{Size} (x{Multiplier:0.0})";
}
