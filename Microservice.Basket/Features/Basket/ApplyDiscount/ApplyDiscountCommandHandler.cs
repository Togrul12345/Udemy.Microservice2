using MediatR;
using Microservice.Basket.Const;
using Microservice.Shared;
using Microservice.Shared.Services;
using Microsoft.Extensions.Caching.Distributed;

namespace Microservice.Basket.Features.Basket.ApplyDiscount
{
    public class ApplyDiscountCommandHandler(BasketService basketService,IIdentityService identityService) : IRequestHandler<ApplyDiscountCommand, ServiceResult>
    {
        public async Task<ServiceResult> Handle(ApplyDiscountCommand request, CancellationToken cancellationToken)
        {
            var hasBasket=await basketService.GetBasketFromCacheAsync(cancellationToken);
            if(hasBasket == null)
            {
                return ServiceResult.Error("Basket not found.", $"Basket for user with id {identityService.GetUserId} not found", System.Net.HttpStatusCode.NotFound);
            }
            var currentBasket = System.Text.Json.JsonSerializer.Deserialize<Microservice.Basket.Data.Basket>(hasBasket);
            if (!currentBasket.Items.Any())
            {
                return ServiceResult.Error("Basket items is empty.", $"Basket items for user with id {identityService.GetUserId} is empty", System.Net.HttpStatusCode.BadRequest);
            }
            currentBasket.ApplyNewDiscountRate(request.discountRate, request.coupon);
            await basketService.SetBasketToCacheAsync(currentBasket, cancellationToken);
            return ServiceResult.SuccessAsNoContent();
        }
    }
}
