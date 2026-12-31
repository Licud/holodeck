using Microsoft.Extensions.DependencyInjection;

namespace Holodeck.Persistence.Sql.DependencyInjection;

public static class Registrations
{
    public static IServiceCollection AddHolodeckPersistence(this IServiceCollection services, Action<AppConfiguration> configure)
    {
        var configuration = new AppConfiguration();

        configure(configuration);

        ArgumentException.ThrowIfNullOrWhiteSpace(configuration.ConnectionString);

        services.AddSingleton(configuration);

        return services;
    }
}
