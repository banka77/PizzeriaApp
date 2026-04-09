using PizzeriaApp.Models;

namespace PizzeriaApp.Services;

public class DataService
{
    private readonly List<Pizza> _pizzas =
    [
        new Pizza { Id = 1, Name = "Маргарита", Description = "Томатный соус, сыр моцарелла", BasePrice = 350, ImageUrl = "margarita.png" },
        new Pizza { Id = 2, Name = "Пепперони", Description = "Пепперони, сыр, томатный соус", BasePrice = 420, ImageUrl = "peperoni.png" },
        new Pizza { Id = 3, Name = "Гавайская", Description = "Курица, ананасы, сыр", BasePrice = 450, ImageUrl = "gavaiskaya.png" },
        new Pizza { Id = 4, Name = "Четыре сыра", Description = "Моцарелла, дорблю, пармезан, чеддер", BasePrice = 500, ImageUrl = "chetiresira.png" }
    ];

    private readonly List<PizzaSize> _sizes =
    [
        new PizzaSize { Size = "Маленькая", Multiplier = 1.0m },
        new PizzaSize { Size = "Средняя", Multiplier = 1.3m },
        new PizzaSize { Size = "Большая", Multiplier = 1.6m }
    ];

    private readonly List<Ingredient> _ingredients =
    [
        new Ingredient { Id = 1, Name = "Сыр", Price = 50 },
        new Ingredient { Id = 2, Name = "Бекон", Price = 80 },
        new Ingredient { Id = 3, Name = "Грибы", Price = 60 },
        new Ingredient { Id = 4, Name = "Оливки", Price = 40 }
    ];

    public List<Pizza> GetPizzas() => _pizzas;

    public Pizza? GetPizzaById(int id) => _pizzas.FirstOrDefault(p => p.Id == id);

    public List<PizzaSize> GetSizes() => _sizes
        .Select(s => new PizzaSize { Size = s.Size, Multiplier = s.Multiplier })
        .ToList();

    public List<Ingredient> GetIngredients() => _ingredients
        .Select(i => i.Clone())
        .ToList();
}
