using Holodeck.Application.DependencyInjection;
using Holodeck.Persistence.Sql.DependencyInjection;

namespace Holodeck.Api.DependencyInjection;

public static class Registrations
{
    public static IServiceCollection AddHolodeckApi(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
        services.AddControllers();
        services.AddOpenApi();
        services.AddHolodeckApplication();
        services.AddHolodeckPersistence(options =>
            options.ConnectionString = configuration.GetConnectionString("Holodeck") ?? string.Empty);

        return services;
    }
}
