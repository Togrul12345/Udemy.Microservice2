using MediatR;
using Microservice.Shared.Extensions;

namespace Microservice.Basket.Features.Basket.GetBasketItem
{
    public static class GetBasketQueryEndpoint
    {public static RouteGroupBuilder GetBasketItemEndpointExt(this RouteGroupBuilder group)
        {
            group.MapGet("/user", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetBasketQuery());
                return result.ToResult();
            }).MapToApiVersion(1, 0);
            return group;
        }
    }
}
