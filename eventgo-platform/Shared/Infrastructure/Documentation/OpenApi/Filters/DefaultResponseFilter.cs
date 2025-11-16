using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace eventgo_platform.Shared.Infrastructure.Documentation.OpenApi.Filters;

public class DefaultResponseFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        foreach (var path in swaggerDoc.Paths.Values)
        {
            foreach (var operation in path.Operations.Values)
            {
                if (!operation.Responses.ContainsKey("500"))
                {
                    operation.Responses.Add("500", new OpenApiResponse
                    {
                        Description = "Unhandled server error"
                    });
                }

                if (!operation.Responses.ContainsKey("401"))
                {
                    operation.Responses.Add("401", new OpenApiResponse
                    {
                        Description = "Unauthorized"
                    });
                }
            }
        }
    }
}
