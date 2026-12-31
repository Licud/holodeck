using Holodeck.Ui.Blazor.Weather.Clients;

namespace Holodeck.Ui.Blazor.DependencyInjection;

public static class Registrations
{
    public static IServiceCollection AddHolodeckUi(this IServiceCollection services, string baseAddress)
    {
        services.AddHttpClient<IWeatherClient, WeatherClient>(client => client.BaseAddress = new Uri(baseAddress));

        return services;
    }
}
