using Microsoft.EntityFrameworkCore;

namespace Users.API.Infrastructure.Database;

public static class DatabaseMigrator {
    public static void Migrate(IServiceProvider serviceProvider) {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        dbContext.Database.Migrate();
    }
}