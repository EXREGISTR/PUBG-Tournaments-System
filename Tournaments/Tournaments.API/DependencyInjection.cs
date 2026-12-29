using System.Text.Json.Serialization;
using API.OpenApiTransformers;
using Application.Common;
using GlobalExceptionHandler;
using JwtAuth;
using Logging;
using Microsoft.AspNetCore.OpenApi;

namespace API;

public static class DependencyInjection {
    public static IServiceCollection AddAPI(this IServiceCollection services, IConfiguration configuration) {
        services.AddAppLogging();
        
        services.AddGlobalExceptionHandler();
        
        services.AddOpenApi(options => {
            options.CreateSchemaReferenceId = (typeInfo) => 
                typeInfo.Type.IsNested && typeInfo.Type.FullName is { } fullName
                    ? fullName.Replace('+', '.')
                    : OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo);

            options.AddSchemaTransformer<StringEnumSchemaTransformer>();
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            options.AddOperationTransformer<BearerSecurityRequirementOperationTransformer>();
        });

        services
            .AddJwtAuthentication(configuration)
            .AddAuthorization();
        
        services
            .AddControllers()
            .AddJsonOptions(options => {
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(allowIntegerValues: false));
            });
        
        services
            .AddHttpContextAccessor()
            .AddScoped<IUserContext, UserContext>();
        
        return services;
    }
}