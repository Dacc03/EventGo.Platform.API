using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;

public static class ErrorHandlingConfigurationExtensions
{
    public static IApplicationBuilder UseGlobalErrorHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = new
                {
                    error = exception?.Message,
                    detail = exception?.InnerException?.Message
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            });
        });

        return app;
    }
}