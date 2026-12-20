using System.Text.Json.Serialization;
using API;
using API.OpenApiTransformers;
using Application;
using Application.Common;
using GlobalExceptionHandler;
using Infrastructure;
using Infrastructure.Database;
using JwtAuth;
using Microsoft.AspNetCore.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGlobalExceptionHandler();
builder.Services.AddOpenApi(options => {
    options.CreateSchemaReferenceId = (typeInfo) => 
        typeInfo.Type.IsNested && typeInfo.Type.FullName is { } fullName
            ? fullName.Replace('+', '.')
            : OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo);

    options.AddSchemaTransformer<StringEnumSchemaTransformer>();
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<BearerSecurityRequirementOperationTransformer>();
});

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddControllers()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(allowIntegerValues: false));
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.UseSwaggerUI(options => {
        options.SwaggerEndpoint("/openapi/v1.json", "TournamentsService API");
    });
    
    DatabaseMigrator.Migrate(app.Services);
}

app.UseExceptionHandler(exceptionHandlerApp => {
    exceptionHandlerApp.Run(async context => {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsync("Unhandled exception");
    });
});
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();