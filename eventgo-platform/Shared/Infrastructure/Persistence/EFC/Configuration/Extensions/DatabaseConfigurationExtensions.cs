using System;
using eventgo_platform.Shared.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace eventgo_platform.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class DatabaseConfigurationExtensions
{
    public static IServiceCollection AddMySqlDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? configuration["Database:ConnectionString"]
            ?? throw new InvalidOperationException("Database connection string was not found.");

        services.AddScoped<IClock, SystemClock>();

        services.AddDbContext<AppDbContext>((_, options) =>
        {
            var serverVersion = ServerVersion.AutoDetect(connectionString);
            options
                .UseMySql(connectionString, serverVersion, builder =>
                {
                    builder.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name);
                    builder.MigrationsHistoryTable("__ef_migrations_history");
                })
                .UseSnakeCaseNamingConvention();
        });

        return services;
    }

    private sealed class SystemClock : IClock
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
