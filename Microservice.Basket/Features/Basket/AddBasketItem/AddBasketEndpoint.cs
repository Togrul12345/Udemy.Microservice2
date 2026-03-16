using MediatR;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.Basket.Features.Basket.AddBasketItem
{
    public static class AddBasketEndpoint
    {
        public static RouteGroupBuilder AddBasketItemEndpointExt(this RouteGroupBuilder group)
        {
            group.MapPost("/items", async ([FromBody] AddBasketItemCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return result.ToResult();
            }).MapToApiVersion(1, 0).AddEndpointFilter<ValidationFilter<AddBasketItemCommand>>();
            return group;
        }
    }
}
