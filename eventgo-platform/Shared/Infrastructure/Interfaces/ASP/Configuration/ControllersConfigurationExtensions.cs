using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;

public static class ControllersConfigurationExtensions
{
    public static IServiceCollection AddControllersWithConfig(this IServiceCollection services)
    {
        services
            .AddControllers(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            })
            .AddJsonOptionsConfig();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var problemDetails = new ValidationProblemDetails(context.ModelState)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed",
                    Detail = "See errors property for additional details"
                };

                return new BadRequestObjectResult(problemDetails);
            };
        });

        return services;
    }
}
