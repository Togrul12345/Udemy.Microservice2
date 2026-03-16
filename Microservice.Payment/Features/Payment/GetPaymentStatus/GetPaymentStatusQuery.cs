using Microservice.Shared;

namespace Microservice.Payment.Features.Payment.GetPaymentStatus
{
    public record GetPaymentStatusQuery(string orderCode):IService<GetPaymentStatusResponse>;
    
    
}
