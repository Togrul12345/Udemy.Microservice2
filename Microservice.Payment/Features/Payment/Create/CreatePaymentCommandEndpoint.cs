using MediatR;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.Payment.Features.Payment.Create
{
    public static class CreatePaymentCommandEndpoint
    {
        public static RouteGroupBuilder MapCreatePaymentEndpoint(this RouteGroupBuilder group)
        {
            group.MapPost("", async ([FromBody]CreatePaymentCommand command, IMediator sender) =>
            {
                var result = await sender.Send(command);
                return result.ToResult();
            }).AddEndpointFilter<ValidationFilter<CreatePaymentCommand>>().RequireAuthorization("Password");
            return group;
        }
    }
}
