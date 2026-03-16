using Microservice.Shared;
using Microservice.Shared.Contracts.Payment;

namespace Microservice.Payment.Features.Payment.Create
{
    public record CreatePaymentCommand(decimal amount, string cardNumber, string cardHolderName, string expirationDate, string cvv, string orderCode) : IService<CreatePaymentResponse>;
}
