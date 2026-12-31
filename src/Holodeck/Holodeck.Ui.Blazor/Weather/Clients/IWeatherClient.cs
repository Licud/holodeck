namespace Holodeck.Ui.Blazor.Weather.Clients;

public interface IWeatherClient
{
    Task<WeatherForecast[]> GetForecastsAsync();
}
