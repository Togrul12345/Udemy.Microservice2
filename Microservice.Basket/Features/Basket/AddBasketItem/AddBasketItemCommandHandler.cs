using MediatR;
using Microservice.Basket.Const;
using Microservice.Basket.Data;
using Microservice.Basket.Dtos;
using Microservice.Shared;
using Microservice.Shared.Services;
using Microsoft.Extensions.Caching.Distributed;
using Basket = Microservice.Basket.Data.Basket;


namespace Microservice.Basket.Features.Basket.AddBasketItem
{
    public class AddBasketItemCommandHandler(BasketService basketService, IIdentityService identityService) : IRequestHandler<AddBasketItemCommand, ServiceResult>
    {
        public async Task<ServiceResult> Handle(AddBasketItemCommand request, CancellationToken cancellationToken)
        {
            var hasBasket = await basketService.GetBasketFromCacheAsync(cancellationToken);
            Microservice.Basket.Data.Basket currentBasket;
            var newBasketItem = new BasketItem(request.CourseId, request.CourseName, request.CoursePrice, request.ImageUrl);
            if (hasBasket == null)
            {


                currentBasket = new Microservice.Basket.Data.Basket(identityService.GetUserId, [newBasketItem]);
                await basketService.SetBasketToCacheAsync(currentBasket, cancellationToken);
                return ServiceResult.SuccessAsNoContent();

            }

            currentBasket = System.Text.Json.JsonSerializer.Deserialize<Microservice.Basket.Data.Basket>(hasBasket)!;

            var existingBasketItem = currentBasket!.Items.FirstOrDefault(i => i.Id == request.CourseId);
            if (existingBasketItem != null)
            {
                currentBasket.Items.Remove(existingBasketItem);
            }
            currentBasket.Items.Add(newBasketItem);
            if (currentBasket.IsApplyDiscountRate)
            {
                currentBasket.ApplyAvailableDiscount();
            }
            await basketService.SetBasketToCacheAsync(currentBasket, cancellationToken);
            return ServiceResult.SuccessAsNoContent();

        }
    }
}
