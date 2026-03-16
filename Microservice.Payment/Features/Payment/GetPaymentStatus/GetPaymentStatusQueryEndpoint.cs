using MediatR;
using Microservice.Payment.Features.Payment.Create;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;

namespace Microservice.Payment.Features.Payment.GetPaymentStatus
{
    public static class GetPaymentStatusQueryEndpoint
    {
        public static RouteGroupBuilder MapGetPaymentStatusEndpoint(this RouteGroupBuilder group)
        {
            group.MapGet("/status/{orderCode}", async ( IMediator sender,string orderCode) =>
            {
                var result = await sender.Send(new GetPaymentStatusQuery(orderCode));
                return result.ToResult();
            }).AddEndpointFilter<ValidationFilter<CreatePaymentCommand>>().RequireAuthorization("ClientCredential");
            return group;
        }
    }
}
