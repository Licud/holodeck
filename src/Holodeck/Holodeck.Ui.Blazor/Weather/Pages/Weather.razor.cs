using Holodeck.Ui.Blazor.Weather.Clients;

namespace Holodeck.Ui.Blazor.Weather.Pages;

public partial class Weather(IWeatherClient weatherClient)
{
    private WeatherForecast[]? forecasts;

    protected override async Task OnInitializedAsync()
    {
        forecasts = await weatherClient.GetForecastsAsync();
    }
}
