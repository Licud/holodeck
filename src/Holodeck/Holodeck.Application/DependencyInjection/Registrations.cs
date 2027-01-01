using Holodeck.Application.Platforms.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Holodeck.Application.DependencyInjection;

public static class Registrations
{
    public static IServiceCollection AddHolodeckApplication(this IServiceCollection services)
    {
        services.AddScoped<IPlatformService, PlatformService>();

        return services;
    }
}
