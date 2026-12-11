
using exam_system.Common.Abstractions;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using StackExchange.Redis;

namespace exam_system.Infrastructure.Caching
{
    public sealed class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(
            IDistributedCache cache,
            ILogger<RedisCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(
            string key,
            CancellationToken cancellationToken)
            where T : class
        {
            try
            {
                var cachedData = await _cache.GetStringAsync(
                    key,
                    cancellationToken);

                if (cachedData is null)
                    return null;

                return JsonSerializer.Deserialize<T>(cachedData);
            }
            catch (RedisException ex)
            {
                _logger.LogWarning(ex,
                    "Failed to read cache for key {Key}", key);

                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex,
                    "Invalid cached data for key {Key}", key);

                return null;
            }
        }

        public async Task SetAsync<T>(
            string key,
            T data,
            TimeSpan expiration,
            CancellationToken cancellationToken)
            where T : class
        {
            var jsonData = JsonSerializer.Serialize(data);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            try
            {
                await _cache.SetStringAsync(
                    key,
                    jsonData,
                    options,
                    cancellationToken);
            }
            catch (RedisException ex)
            {
                _logger.LogWarning(ex,
                    "Failed to store cache for key {Key}", key);
            }
        }
    }
}
