using Application.Tournaments.UseCases.Queries.UserPerspective.Stages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace Infrastructure.Cache;

internal sealed class TournamentStagesCache : ITournamentStagesCache {
    private readonly ILogger<TournamentStagesCache> logger;
    private readonly IDatabase redis;
    private readonly IServer server;
    private readonly RedisCacheConfig config;
    
    public TournamentStagesCache(
        IConnectionMultiplexer connectionMultiplexer,
        ILogger<TournamentStagesCache> logger,
        IOptions<RedisCacheConfig> config) {
        redis = connectionMultiplexer.GetDatabase();
        server = connectionMultiplexer.GetServer(connectionMultiplexer.GetEndPoints().First());
        this.logger = logger;
        this.config = config.Value;
    }

    public async Task<T> LoadOrSave<T>(
        Guid stageId,
        int[] groups, 
        Func<Task<T>> provider) 
        where T : class {
        var key = CreateKey(typeof(T), stageId, groups);
        
        var dataJson = await GetString(key);
        if (dataJson != null) {
            try {
                var existingData = JsonConvert.DeserializeObject<T>(dataJson);
                
                if (existingData != null) return existingData;

                await DeleteByKey(key);
                logger.LogWarning("Deleted key {key} with null value. Why existed null value?", key);
                
                return await provider();
            } catch (JsonException exception) {
                logger.LogError(exception, "Json exception. Key: {key}. Value: {value}", key, dataJson);
                throw;
            }
        }
        
        var data = await provider();

        await SetString(key, JsonConvert.SerializeObject(data));
        
        return data;
    }
    
    public async Task ClearForStage(Guid stageId, int[] groups) {
        var pattern = $"{CreateKeyPrefix(stageId, groups)}-*";
        
        var keys = server
            .Keys(pattern: pattern)
            .ToArray();
        
        if (keys.Length == 0) return;
        
        try { 
            var deletedKeysCount = await redis.KeyDeleteAsync(keys);

            if (deletedKeysCount == 0) {
                logger.LogInformation("No keys deleted. Key pattern: {pattern}", pattern);
            } else {
                logger.LogInformation("{count} keys deleted for pattern: {pattern}", deletedKeysCount, pattern);
            }
            
        } catch (Exception exception) {
            logger.LogError(
                exception, 
                "Cleaning data for stage {stageId} for groups {groups} failed",
                stageId, string.Join(",", groups));
        }
    }
    
    private async Task<string?> GetString(string key) {
        try { 
            var dataJson = await redis.StringGetAsync(key);
            return dataJson;
        } catch (Exception exception) {
            logger.LogError(exception, "Load failed. Key: {key}", key);
            return null;
        }
    }

    private async Task SetString(string key, string dataJson) {
        try {
            await redis.StringSetAsync(key, dataJson, TimeSpan.FromHours(config.StageDataLifetimeInHours));
        } catch (Exception exception) {
            logger.LogError(exception, "Save failed. Key: {key}. Value: {value}", key, dataJson);
        }
    }

    private async Task DeleteByKey(string key) {
        try {
            await redis.KeyDeleteAsync(key);
        } catch (Exception exception) {
            logger.LogError(exception, "Delete failed. Key: {key}", key);
        }
    }

    private static string CreateKey(Type dataType, Guid stageId, int[] groups) => 
        $"{CreateKeyPrefix(stageId, groups)}-{dataType.Name}";

    private static string CreateKeyPrefix(Guid stageId, int[] groups) {
        var groupsPart = "";
        
        if (groups.Length > 0) {
            groupsPart = "-" + string.Join(",", groups);
        }

        return $"{stageId}{groupsPart}";
    } 
}