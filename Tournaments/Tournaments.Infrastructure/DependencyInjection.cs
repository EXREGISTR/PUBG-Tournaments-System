using Application.Common;
using Application.Common.Clients;
using Application.Common.Repositories;
using Application.Common.Repositories.Tournaments;
using Application.Tournaments;
using Application.Tournaments.UseCases.Queries.UserPerspective.Stages;
using Infrastructure.BackgroundJobs.Tournaments;
using Infrastructure.Cache;
using Infrastructure.Clients;
using Infrastructure.Database;
using Infrastructure.Database.Repositories;
using Infrastructure.Database.Repositories.Tournaments;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using StackExchange.Redis;

namespace Infrastructure;

public static class DependencyInjection {
    extension(IServiceCollection services) {
        public IServiceCollection AddInfrastructure(IConfiguration configuration) {
            var databaseConnectionString = 
                configuration.GetConnectionString("Database")
                ?? throw new NullReferenceException("Database connection string is null");

            var redisConnectionString = 
                configuration.GetConnectionString("Redis") 
                ?? throw new NullReferenceException("Redis connection string is null");
            
            services
                .AddBackgroundJobs(databaseConnectionString)
                .AddDatabase(databaseConnectionString)
                .AddRedis(redisConnectionString)
                .AddUsersClient(configuration);
            
            return services;
        }

        private IServiceCollection AddRedis(string connectionString) {
            var multiplexer = ConnectionMultiplexer.Connect(
                connectionString,
                options => {
                    options.AbortOnConnectFail = false;
                });
            
            services
                .AddSingleton<IConnectionMultiplexer>(multiplexer)
                .AddSingleton<ITournamentStagesCache, TournamentStagesCache>();

            services.AddOptions<RedisCacheConfig>()
                .BindConfiguration("Redis")
                .ValidateDataAnnotations()
                .ValidateOnStart();
            
            return services;
        }

        private IServiceCollection AddUsersClient(IConfiguration configuration) {
            var usersClientConfig = configuration.GetSection("UsersClient");

            if (!bool.TryParse(usersClientConfig["UseMock"], out var useMock)) {
                throw new Exception("UsersClient.UseMock is invalid");
            }

            var baseUrl = 
                usersClientConfig["BaseUrl"] 
                ?? throw new Exception("UsersClient.BaseUrl is invalid");
            
            if (useMock) {
                services.AddScoped<IUsersClient, MockUsersClient>();
            } else {
                services.AddHttpClient<IUsersClient, UsersClient>(options => {
                    options.BaseAddress = new Uri(baseUrl);
                });
            }
            
            return services;
        }

        private IServiceCollection AddBackgroundJobs(string connectionString) {
            services.AddQuartz(quartz => {
                quartz.UsePersistentStore(store => {
                    store.UsePostgres(builder => {
                        builder.ConnectionString = connectionString;
                        builder.TablePrefix = "quartz.qrtz_";
                    });
                    store.UseNewtonsoftJsonSerializer();
                    store.PerformSchemaValidation = true;
                });
            });

            services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);
            
            services.AddSingleton<ITournamentsScheduler, TournamentsScheduler>();
            
            return services;
        }

        private IServiceCollection AddDatabase(string connectionString) {
            services
                .AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString))
                .AddScoped<IUnitOfWork>(x => x.GetRequiredService<AppDbContext>());
            
            services
                .AddScoped<ITournamentsRepository, TournamentsRepository>()
                .AddScoped<ITournamentsQueryRepository, TournamentsQueryRepository>()
                .AddScoped<ITournamentStagesQueryRepository, TournamentStagesQueryRepository>();

            services.AddScoped<ITeamsRepository, TeamsRepository>();
            
            services.AddScoped<IMapsRepository, MapsRepository>();
            
            return services;
        }
    }
}