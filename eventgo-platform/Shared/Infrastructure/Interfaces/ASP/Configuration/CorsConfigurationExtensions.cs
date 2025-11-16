using Microsoft.Extensions.DependencyInjection;

namespace eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;

public static class CorsConfigurationExtensions
{
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("Default",
                builder =>
                {
                    builder
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowAnyOrigin();
                });
        });

        return services;
    }
}