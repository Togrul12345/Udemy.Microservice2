using Microservice.Payment.Repositories;

namespace Microservice.Payment.Features.Payment.GetAllPaymentsByUserId
{
    public record GetAllPaymentsByUserIdResponse(Guid id,decimal amount, string orderCode, DateTime created, Status status);

}
