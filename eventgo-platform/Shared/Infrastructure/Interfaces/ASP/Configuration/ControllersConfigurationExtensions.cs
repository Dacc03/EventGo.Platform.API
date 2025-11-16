using Microsoft.Extensions.DependencyInjection;

namespace eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;

public static class ControllersConfigurationExtensions
{
    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services
            .AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
                options.JsonSerializerOptions.WriteIndented = true;
            });

        return services;
    }
}