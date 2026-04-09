using System.Text.Json;
using PizzeriaApp.Models;

namespace PizzeriaApp.Services;

public class OrderStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public OrderStorageService()
    {
        var projectFolder = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", ".."));

        _filePath = Path.Combine(projectFolder, "orders.json");
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        if (!File.Exists(_filePath))
            return new List<Order>();

        await using var stream = File.OpenRead(_filePath);
        var orders = await JsonSerializer.DeserializeAsync<List<Order>>(stream, _jsonOptions);
        return orders ?? new List<Order>();
    }

    public async Task SaveOrderAsync(Order order)
    {
        var orders = await GetOrdersAsync();
        orders.Add(order);

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, orders, _jsonOptions);
    }

    public string GetFilePath()
    {
        return _filePath;
    }
}