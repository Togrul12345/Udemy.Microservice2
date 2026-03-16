using MediatR;
using Microservice.Shared.Extensions;

namespace Microservice.Basket.Features.Basket.RemoveDiscount
{
    public static class RemoveDiscountCommandEndpoint
    {
        public static RouteGroupBuilder RemoveDiscountCommandEndpointExt(this RouteGroupBuilder group)
        {
            group.MapDelete("RemoveDiscount", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new RemoveDiscountCommand());
                return result.ToResult();
            }).MapToApiVersion(1,0);
            return group;
        }
    }
}
