using Microservice.Basket.Const;
using Microservice.Basket.Data;
using Microservice.Shared.Services;
using Microsoft.Extensions.Caching.Distributed;

namespace Microservice.Basket.Features.Basket
{
    public class BasketService(IDistributedCache cache, IIdentityService identityService)
    {
        public string GetCacheKey() => string.Format(BasketConst.BasketCacheKey, identityService.GetUserId);
        public string GetCacheKey(Guid userId) => string.Format(BasketConst.BasketCacheKey, userId);
        public async Task<string?> GetBasketFromCacheAsync(CancellationToken cancellationToken) => cache.GetString(GetCacheKey());
        public async Task SetBasketToCacheAsync(Microservice.Basket.Data.Basket basket, CancellationToken cancellationToken)
        {
            var jsonData = System.Text.Json.JsonSerializer.Serialize(basket);
            await cache.SetStringAsync(GetCacheKey(), jsonData, cancellationToken);

        }
        public async Task RemoveBasketFromCacheAsync(Guid userId,CancellationToken cancellationToken) => await cache.RemoveAsync(GetCacheKey(userId), cancellationToken);
    }
}
