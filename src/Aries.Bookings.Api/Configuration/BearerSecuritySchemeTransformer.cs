using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Aries.Bookings.Api.Configuration;

/// <summary>Declares the bearer JWT scheme in the OpenAPI document (api-contract C7).</summary>
internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "The accessToken from POST /api/sessions or POST /api/demo-sessions.",
            },
        };
        return Task.CompletedTask;
    }
}
