using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Services;

public class RedisCacheService(ILogger<RedisCacheService> logger, IDistributedCache cache)
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);
    
    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        try
        {
            var data = await cache.GetAsync(key, ct);

            if(data == null) return null;

            try
            {
                return JsonSerializer.Deserialize<T>(data, JsonOptions);
            }
            catch(JsonException ex)
            {
                logger.LogWarning(ex, "Invalid cache data for {key}.", key);

                await RemoveAsync(key);

                return null;
            }
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            logger.LogWarning(ex, "Redis unavailable. Cache read skipped.");
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default)
    {
        try
        {
            var data = JsonSerializer.SerializeToUtf8Bytes(
                value,
                JsonOptions
            );

            await cache.SetAsync(
                key,
                data,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = ttl
                },
                ct
            );
        }
        catch (Exception ex) when (
            ex is RedisException or TimeoutException)
        {
            logger.LogWarning(
                ex,
                "Redis unavailable. Cache write skipped."
            );
        }
    }

   public async Task RemoveAsync(
        string key,
        CancellationToken ct = default)
    {
        try
        {
            await cache.RemoveAsync(key, ct);
        }
        catch (Exception ex) when (
            ex is RedisException or TimeoutException)
        {
            logger.LogWarning(
                ex,
                "Redis unavailable. Cache invalidation skipped."
            );
        }
    }
}