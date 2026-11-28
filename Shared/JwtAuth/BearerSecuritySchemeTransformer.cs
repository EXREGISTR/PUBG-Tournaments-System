using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace JwtAuth;

public sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer {
    public Task TransformAsync(
        OpenApiDocument document, 
        OpenApiDocumentTransformerContext context, 
        CancellationToken cancellationToken) {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        var securityScheme = new OpenApiSecurityScheme {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Вставьте ваш Access Token (без слова Bearer)."
        };

        document.Components.SecuritySchemes.Add("Bearer", securityScheme);

        return Task.CompletedTask;
    }
}