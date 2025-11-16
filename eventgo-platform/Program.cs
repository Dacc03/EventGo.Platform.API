using Cortex.Mediator;
using eventgo_platform.Shared.Extensions;
using eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;
using eventgo_platform.Shared.Infrastructure.Documentation.OpenApi.Configuration;
using eventgo_platform.Shared.Infrastructure.Mediator;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------
// 🔧 1. Add Shared Services (Infraestructura global)
// --------------------------------------------
builder.Services
    .AddSwaggerDocumentation()           // Swagger con soporte JWT
    .AddSharedInfrastructure(builder.Configuration) // Persistence + JWT + Mediator
    .AddCorsPolicy()                     // CORS default
    .AddApiControllers()                 // Controllers + JSON config
    .ConfigureJsonOptions();             // JSON para MinimalAPI y Controllers
builder.Services.AddCortexMediator(cfg =>
{
    cfg.AddRepository(typeof(AssemblyMarker));
});
builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

// --------------------------------------------
// builder.Services.AddIamModule();
// builder.Services.AddEventsModule();
// builder.Services.AddQuotesModule();
// builder.Services.AddTasksModule();
// --------------------------------------------

// Build app
var app = builder.Build();

// --------------------------------------------
// 🚀 3. Configure HTTP pipeline
// --------------------------------------------

// Swagger (solo en desarrollo)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Global Exception Handler
app.UseGlobalErrorHandler();

// CORS
app.UseCors("Default");

// JWT Authentication
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Run application
app.Run();