using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace eventgo_platform.Shared.Extensions;

public static class AppBuilderExtensions
{
    public static WebApplication UseSharedInfrastructure(this WebApplication app)
    {
        // Swagger (solo en desarrollo)
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        // Error handling (si agregamos custom middleware)
        app.UseExceptionHandler("/error");

        // Authentication / Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}