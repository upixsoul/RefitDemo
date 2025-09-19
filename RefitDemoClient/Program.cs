using Refit;
using RefitDemoClient.Interfaces;

namespace RefitDemoClient;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        
        var api = RestService.For<IWeatherApi>("http://localhost:5003/");
        var response = await api.GetWeatherAsync("Guadalajara");

        Console.WriteLine($"Ciudad: {response.City}");
        Console.WriteLine($"Temperatura: {response.Temperature}");
        Console.WriteLine($"Condición: {response.Condition}");
    }
}