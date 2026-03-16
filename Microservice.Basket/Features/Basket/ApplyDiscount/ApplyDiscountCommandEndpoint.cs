using MediatR;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;

namespace Microservice.Basket.Features.Basket.ApplyDiscount
{
    public static class ApplyDiscountCommandEndpoint
    {
        public static RouteGroupBuilder ApplyDiscountCommandEndpointExt(this RouteGroupBuilder group)
        {
            group.MapPut("/apply-discount", async ( ApplyDiscountCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return result.ToResult();
            }).MapToApiVersion(1, 0).AddEndpointFilter<ValidationFilter<ApplyDiscountCommand>>();
            return group;
        }
    }
}
