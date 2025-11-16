using Cortex.Mediator;
using Cortex.Mediator.Pipeline;
using eventgo_platform.Shared.Application;
using eventgo_platform.Shared.Application.Behaviors;
using eventgo_platform.Shared.Infrastructure.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace eventgo_platform.Shared.Infrastructure.Mediator.Extensions;

public static class MediatorExtensions
{
    public static IServiceCollection AddMediatorInfrastructure(this IServiceCollection services)
    {
        services.AddCortexMediator(options =>
        {
            options.RegisterServicesFromAssemblyContaining<IApplicationAssemblyMarker>();
        });

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }
}
