using Holodeck.Ui.Blazor.Platforms.Clients;
using Holodeck.Ui.Blazor.Weather.Clients;

namespace Holodeck.Ui.Blazor.DependencyInjection;

public static class Registrations
{
    public static IServiceCollection AddHolodeckUi(this IServiceCollection services, IConfiguration configuration, string hostBaseAddress)
    {
        var apiBaseAddress = configuration["ApiBaseAddress"] ?? hostBaseAddress;

        services.AddHttpClient<IWeatherClient, WeatherClient>(client => client.BaseAddress = new Uri(hostBaseAddress));
        services.AddHttpClient<IPlatformClient, PlatformClient>(client => client.BaseAddress = new Uri(apiBaseAddress));

        return services;
    }
}
