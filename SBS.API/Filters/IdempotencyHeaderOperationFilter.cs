using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SBS.API.Filters;

public class IdempotencyHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasIdempotencyFilter = context.ApiDescription.ActionDescriptor.EndpointMetadata
            .OfType<RequiresIdempotencyKeyAttribute>()
            .Any();

        if (!hasIdempotencyFilter) return;

        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = IdempotencyHeader.HeaderName,
            In = ParameterLocation.Header,
            Required = true,
            Schema = new OpenApiSchema { Type = "string", Format = "uuid" },
            Description = "Unique key to ensure idempotent request processing."
        });
    }
}
