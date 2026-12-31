using System.Net.Http.Json;

namespace Holodeck.Ui.Blazor.Weather.Clients;

internal class WeatherClient(HttpClient http) : IWeatherClient
{
    public async Task<WeatherForecast[]> GetForecastsAsync() =>
        await http.GetFromJsonAsync<WeatherForecast[]>("sample-data/weather.json") ?? [];
}
