using JwtAuth;
using Logging;
using Users.API;
using Users.API.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppLogging();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddConfiguredIdentity()
    .AddControllers();

builder.Services.AddOpenApi(options => {
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<BearerSecurityRequirementOperationTransformer>();
});

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.UseSwaggerUI(options => {
        options.SwaggerEndpoint("/openapi/v1.json", "TournamentsService API");
    });
    
    DatabaseMigrator.Migrate(app.Services);
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();