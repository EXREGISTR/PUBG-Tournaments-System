using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Users.API.Entities;

namespace Users.API.Infrastructure;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid> {
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder) {
        base.OnModelCreating(builder);
        
        builder.Entity<RefreshToken>(entity => {
            entity.HasKey(x => x.Id);
            
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.Property(x => x.UserId);
            entity.Property(x => x.TokenHash);
            entity.Property(x => x.ExpiresAt);
            entity.Property(x => x.IsRevoked);
            entity.Property(x => x.CreatedAt);
            
            entity.HasIndex(t => t.TokenHash)
                .IsUnique();
        });
    }
}