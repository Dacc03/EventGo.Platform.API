using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace eventgo_platform.Shared.Infrastructure.Interfaces.ASP.Configuration;

public static class JsonOptionsExtensions
{
    public static IMvcBuilder AddJsonOptionsConfig(this IMvcBuilder builder)
    {
        return builder.AddJsonOptions(ConfigureJsonOptions);
    }

    public static void ConfigureJsonOptions(JsonOptions options)
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    }
}
