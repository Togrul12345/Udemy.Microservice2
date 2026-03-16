using Asp.Versioning;
using Asp.Versioning.Builder;
using Microservice.Payment.Features.Payment.Create;
using Microservice.Payment.Features.Payment.GetAllPaymentsByUserId;
using Microservice.Payment.Features.Payment.GetPaymentStatus;

namespace Microservice.Payment.Features.Payment
{
    public static class PaymentEndpoint
    {
        public static void CreatePaymentEndpoint(this WebApplication app,ApiVersionSet version)
        {
            app.MapGroup("/api/v{version:apiVersion}/payments").WithApiVersionSet(version).WithTags("Payments").MapCreatePaymentEndpoint().GetAllPaymentsByUserIdEndpointExt().MapGetPaymentStatusEndpoint();
        }
    }
}
