using eventgo_platform.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using eventgo_platform.Shared.Infrastructure.Security.Jwt;
using eventgo_platform.Shared.Infrastructure.Mediator.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eventgo_platform.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Persistence (EF Core + MySQL + UnitOfWork)
        services
            .AddMySqlDatabase(configuration)
            .AddPersistence();

        // JWT Authentication
        services.AddJwtAuthentication(configuration);

        // Domain Events using Cortex mediator
        services.AddDomainEventDispatcher();

        return services;
    }
}