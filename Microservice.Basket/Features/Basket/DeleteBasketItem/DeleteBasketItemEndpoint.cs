using MediatR;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;

namespace Microservice.Basket.Features.Basket.DeleteBasketItem
{
    public static class DeleteBasketItemEndpoint
    {
        public static RouteGroupBuilder DeleteBasketItemEndpointItemExt(this RouteGroupBuilder group)
        {
            group.MapDelete("/item/{Id:guid}", async (Guid Id,IMediator mediator) =>
            {
                var result = await mediator.Send(new DeleteBasketItemCommand(Id));
                return result.ToResult();
            }).MapToApiVersion(1, 0).AddEndpointFilter<ValidationFilter<DeleteBasketItemCommand>>();
            return group;
        }
    }
}
