using Microsoft.EntityFrameworkCore;
using Users.API.Infrastructure.Database;

namespace Users.API.Infrastructure.Jwt;

public class RefreshTokenCleanupBackgroundService(
    IServiceScopeFactory scopeFactory, 
    ILogger<RefreshTokenCleanupBackgroundService> logger) 
    : BackgroundService {
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(6);
    private static readonly TimeSpan RetentionPeriod = TimeSpan.FromDays(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        using var timer = new PeriodicTimer(CleanupInterval);

        while (await timer.WaitForNextTickAsync(stoppingToken)) { 
            try {
                using var scope = scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var cutoff = DateTime.UtcNow - RetentionPeriod;

                var deleted = await dbContext.RefreshTokens
                    .Where(t => (t.IsRevoked || t.ExpiresAt < DateTime.UtcNow)
                                && t.CreatedAt < cutoff)
                    .ExecuteDeleteAsync(stoppingToken);

                if (deleted > 0) {
                    logger.LogInformation("Deleted {Count} stale refresh tokens", deleted);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException) {
                logger.LogError(exception, "Failed to clean up refresh tokens");
            }
        }
    }
}