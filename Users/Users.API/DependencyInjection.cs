using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Users.API.Application;
using Users.API.Entities;
using Users.API.Infrastructure;
using Users.API.Infrastructure.Database;
using Users.API.Infrastructure.Jwt;

namespace Users.API;

public static class DependencyInjection {
    extension(IServiceCollection services) {
        public IServiceCollection AddApplication() =>
            services
                .AddScoped<AuthService>();

        public IServiceCollection AddConfiguredIdentity() {
            services
                .AddIdentity<ApplicationUser, IdentityRole>(options => {
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                })
                .AddEntityFrameworkStores<AppDbContext>();
            
            return services;
        }
        
        public IServiceCollection AddInfrastructure(IConfiguration configuration) {
            var connectionString = configuration.GetConnectionString("Database");

            if (connectionString == null) {
                throw new NullReferenceException("Database connection string is null");
            }
            
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
            
            services.AddTransient<JwtTokenGenerator>();
            services.AddOptions<JwtConfig>()
                .BindConfiguration(JwtConfig.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();
            
            services.AddHostedService<RefreshTokenCleanupBackgroundService>();
            
            return services;
        }
    }
}