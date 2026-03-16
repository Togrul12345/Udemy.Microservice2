using MediatR;
using Microservice.Basket.Const;
using Microservice.Basket.Dtos;
using Microservice.Shared;
using Microservice.Shared.Services;
using Microsoft.Extensions.Caching.Distributed;

namespace Microservice.Basket.Features.Basket.GetBasketItem
{
    public class GetBasketQueryHandler(BasketService basketService, IIdentityService identityService) : IRequestHandler<GetBasketQuery, ServiceResult<BasketDto>>
    {
        public async Task<ServiceResult<BasketDto>> Handle(GetBasketQuery request, CancellationToken cancellationToken)
        {
            var hasBasket = await basketService.GetBasketFromCacheAsync(cancellationToken);
            if (hasBasket == null)
            {
                return new ServiceResult<BasketDto>()
                {
                    Status = System.Net.HttpStatusCode.NotFound,
                    Fail = new Microsoft.AspNetCore.Mvc.ProblemDetails()
                    {
                        Title = "Not Found",
                        Detail = "The requested resource was not found."
                    }
                };
            }
            else
            {
                var currentBasket = System.Text.Json.JsonSerializer.Deserialize<BasketDto>(hasBasket);
                return new ServiceResult<BasketDto>()
                {
                    Status = System.Net.HttpStatusCode.OK,
                    Fail = null,
                    Data = currentBasket
                };
            }
        }
    }
}
