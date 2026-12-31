using Holodeck.Application.DependencyInjection;
using Holodeck.Persistence.Sql.DependencyInjection;

namespace Holodeck.Api.DependencyInjection;

public static class Registrations
{
    public static IServiceCollection AddHolodeckApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddOpenApi();
        services.AddHolodeckApplication();
        services.AddHolodeckPersistence(options =>
            options.ConnectionString = configuration.GetConnectionString("Holodeck") ?? string.Empty);

        return services;
    }
}
