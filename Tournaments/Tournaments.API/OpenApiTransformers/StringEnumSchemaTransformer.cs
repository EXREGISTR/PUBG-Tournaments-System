using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace API.OpenApiTransformers;

internal sealed class StringEnumSchemaTransformer : IOpenApiSchemaTransformer {
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken) {
        var type = Nullable.GetUnderlyingType(context.JsonTypeInfo.Type)
                   ?? context.JsonTypeInfo.Type;

        if (!type.IsEnum)
            return Task.CompletedTask;

        schema.Type = JsonSchemaType.String;
        schema.Enum = Enum.GetNames(type)
            .Select(JsonNode (name) => JsonValue.Create(name))
            .ToList();

        return Task.CompletedTask;
    }
}