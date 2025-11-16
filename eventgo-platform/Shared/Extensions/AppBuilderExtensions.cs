using eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace eventgo_platform.Shared.Extensions;

public static class AppBuilderExtensions
{
    public static WebApplication UseSharedInfrastructure(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseExceptionHandler();
        app.UseRouting();
        app.UseCors(CorsConfigurationExtensions.DefaultCorsPolicy);
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        return app;
    }
}
