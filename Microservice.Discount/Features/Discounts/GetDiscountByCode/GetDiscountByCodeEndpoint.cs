using MediatR;
using Microservice.Shared.Extensions;

namespace Microservice.Discount.Features.Discounts.GetDiscountByCode
{
    public static class GetDiscountByCodeEndpoint
    {
        public static RouteGroupBuilder GetDiscountByCodeEndpointExt(this RouteGroupBuilder group)
        {
            group.MapGet("/{code:length(10)}", async (string code, IMediator mediator) =>
            {
                var result = await mediator.Send(new GetDiscountByCodeQuery(code));
                return result.ToResult();
            }).MapToApiVersion(1, 0);
            return group;
        }
    }
}
