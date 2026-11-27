using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Basket.API.Data;

public class CachedBasketRepository(
    IBasketRepository repository,
    IDistributedCache cache,
    ILogger<CachedBasketRepository> logger) : IBasketRepository
{
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
        SlidingExpiration = TimeSpan.FromMinutes(10)
    };

    public async Task<ShoppingCart> GetBasket(string userName, CancellationToken cancellationToken = default)
    {
        var cacheKey = GetCacheKey(userName);
        var cachedBasket = await cache.GetStringAsync(cacheKey, cancellationToken);

        if (cachedBasket is not null)
        {
            try
            {
                var cachedCart = JsonSerializer.Deserialize<ShoppingCart>(cachedBasket);

                if (cachedCart is not null)
                {
                    return cachedCart;
                }
            }
            catch (JsonException exception)
            {
                logger.LogWarning(exception,
                    "Unable to deserialize cached basket for cache key {CacheKey}. Refreshing it from persistence.",
                    cacheKey);
            }
        }

        var basket = await repository.GetBasket(userName, cancellationToken);

        await cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(basket),
            CacheOptions,
            cancellationToken);

        return basket;
    }

    public async Task<ShoppingCart> StoreBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
    {
        var storedBasket = await repository.StoreBasket(basket, cancellationToken);

        await cache.SetStringAsync(
            GetCacheKey(storedBasket.UserName),
            JsonSerializer.Serialize(storedBasket),
            CacheOptions,
            cancellationToken);

        return storedBasket;
    }

    public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
    {
        var deleted = await repository.DeleteBasket(userName, cancellationToken);

        await cache.RemoveAsync(GetCacheKey(userName), cancellationToken);

        return deleted;
    }

    private static string GetCacheKey(string userName) => $"basket:{userName}";
}
