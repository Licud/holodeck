using Microsoft.Extensions.DependencyInjection;

namespace Holodeck.Application.DependencyInjection;

public static class Registrations
{
    public static IServiceCollection AddHolodeckApplication(this IServiceCollection services)
    {
        return services;
    }
}
