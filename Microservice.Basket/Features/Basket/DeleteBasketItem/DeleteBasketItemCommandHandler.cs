using MediatR;
using Microservice.Basket.Const;
using Microservice.Basket.Dtos;
using Microservice.Shared;
using Microservice.Shared.Services;
using Microsoft.Extensions.Caching.Distributed;

namespace Microservice.Basket.Features.Basket.DeleteBasketItem
{
    public class DeleteBasketItemCommandHandler(BasketService basketService,IIdentityService identityService) : IRequestHandler<DeleteBasketItemCommand, ServiceResult>
    {
        public async Task<ServiceResult> Handle(DeleteBasketItemCommand request, CancellationToken cancellationToken)
        {
            var basketData = await basketService.GetBasketFromCacheAsync(cancellationToken);
            if (string.IsNullOrEmpty(basketData))
            {
                return ServiceResult.Error("Basket not found.", $"Basket for user with id {identityService.GetUserId} not found", System.Net.HttpStatusCode.NotFound);
            }
            var basket = System.Text.Json.JsonSerializer.Deserialize<Microservice.Basket.Data.Basket>(basketData);
            var itemToRemove = basket.Items.FirstOrDefault(i => i.Id == request.CourseId);
            if (itemToRemove == null)
            {
                return ServiceResult.Error("Item not found in basket.", $"Item with id {request.CourseId} not found in basket", System.Net.HttpStatusCode.NotFound);
            }
            basket.Items.Remove(itemToRemove);
           await basketService.SetBasketToCacheAsync(basket, cancellationToken);
            return ServiceResult.SuccessAsNoContent();

        }
    }
}
