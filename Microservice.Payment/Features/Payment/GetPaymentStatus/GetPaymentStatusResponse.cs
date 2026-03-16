namespace Microservice.Payment.Features.Payment.GetPaymentStatus
{
    public record GetPaymentStatusResponse(Guid PaymentId,bool IsPaid);
    
}
