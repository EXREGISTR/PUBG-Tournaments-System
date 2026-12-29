using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;

namespace Logging;

public static class LoggingExtensions {
    public static IServiceCollection AddAppLogging(this IServiceCollection services) {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger();

        services.AddSerilog();
        
        return services;
    }
}