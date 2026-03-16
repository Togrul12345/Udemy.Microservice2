using MediatR;
using Microservice.Shared.Extensions;

namespace Microservice.Payment.Features.Payment.GetAllPaymentsByUserId
{
    public static class GetAllPaymentsByUserIdEndpoint
    {
        public static RouteGroupBuilder GetAllPaymentsByUserIdEndpointExt(this RouteGroupBuilder group)
        {
            group.MapGet("", async ( IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllPaymentsByUserIdQuery());
                return result.ToResult();
            }).WithOpenApi().MapToApiVersion(1, 0).RequireAuthorization("ClientCredential");
            return group;
        }
    }
}
