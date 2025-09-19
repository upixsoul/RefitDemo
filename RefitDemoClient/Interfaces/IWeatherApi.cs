using Refit;

namespace RefitDemoClient.Interfaces;

public interface IWeatherApi
{
    [Get("/api/Weather/{city}")]
    Task<WeatherResponse> GetWeatherAsync(string city);
}

public class WeatherResponse
{
    public string City { get; set; }
    public string Temperature { get; set; }
    public string Condition { get; set; }
}