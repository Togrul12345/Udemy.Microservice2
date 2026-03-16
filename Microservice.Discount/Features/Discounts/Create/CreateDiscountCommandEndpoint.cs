using MediatR;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;

namespace Microservice.Discount.Features.Discounts.Create
{
    public static class CreateDiscountCommandEndpoint
    {
        public static RouteGroupBuilder CreateDiscountEndpointExt(this RouteGroupBuilder group)
        {
            group.MapPost("/", async (CreateDiscountCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return result.ToResult();
            }).WithOpenApi().MapToApiVersion(1, 0).AddEndpointFilter<ValidationFilter<CreateDiscountCommand>>();
            return group;
        }
    }
}
