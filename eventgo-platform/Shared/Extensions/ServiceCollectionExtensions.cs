using eventgo_platform.Shared.Domain.Repositories;
using eventgo_platform.Shared.Infrastructure.Documentation.OpenApi.Configuration;
using eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;
using eventgo_platform.Shared.Infrastructure.Mediator.Extensions;
using eventgo_platform.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using eventgo_platform.Shared.Infrastructure.Persistence.EFC.Repositories;
using eventgo_platform.Shared.Infrastructure.Security.Jwt;
using eventgo_platform.Shared.Infrastructure.Security.PasswordHashing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eventgo_platform.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddControllersWithConfig()
            .AddCorsPolicies(configuration)
            .AddGlobalExceptionHandler();

        services
            .AddMySqlDatabase(configuration);

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<,>), typeof(BaseRepository<,>));

        services
            .AddJwtAuthentication(configuration);

        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSwaggerDocumentation();
        services.AddMediatorInfrastructure();

        return services;
    }
}
