using StackExchange.Redis;
using System.Text.Json;

namespace StaffEngineer.Api.Services;

public class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer? _redis;
    private readonly ILogger<RedisCacheService> _logger;
    private IDatabase? Database => _redis?.GetDatabase();

    public RedisCacheService(IConfiguration configuration, ILogger<RedisCacheService> logger)
    {
        _logger = logger;
        var connectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        try
        {
            var options = ConfigurationOptions.Parse(connectionString);
            options.ConnectTimeout = 2000;
            options.SyncTimeout = 2000;
            options.AbortOnConnectFail = false;
            _redis = ConnectionMultiplexer.Connect(options);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis is not available. Caching will be disabled.");
            _redis = null;
        }
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        if (Database == null) return default;
        try
        {
            var value = await Database.StringGetAsync(key);
            if (value.IsNullOrEmpty) return default;
            return JsonSerializer.Deserialize<T>(value!);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis GET failed for key {Key}", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        if (Database == null) return;
        try
        {
            var serialized = JsonSerializer.Serialize(value);
            await Database.StringSetAsync(key, serialized, expiry ?? TimeSpan.FromMinutes(10));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis SET failed for key {Key}", key);
        }
    }

    public async Task RemoveAsync(string key)
    {
        if (Database == null) return;
        try
        {
            await Database.KeyDeleteAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis DELETE failed for key {Key}", key);
        }
    }

    public async Task<bool> ExistsAsync(string key)
    {
        if (Database == null) return false;
        try
        {
            return await Database.KeyExistsAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis EXISTS failed for key {Key}", key);
            return false;
        }
    }
}
