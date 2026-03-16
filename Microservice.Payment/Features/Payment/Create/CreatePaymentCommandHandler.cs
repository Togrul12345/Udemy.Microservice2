using MediatR;
using Microservice.Payment.Repositories;
using Microservice.Shared;
using Microservice.Shared.Contracts.Payment;
using Microservice.Shared.Services;

namespace Microservice.Payment.Features.Payment.Create
{
    public class CreatePaymentCommandHandler(AppDbContext context, IIdentityService identityService) : IRequestHandler<CreatePaymentCommand, ServiceResult<CreatePaymentResponse>>
    {
        public async Task<ServiceResult<CreatePaymentResponse>> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            var userId = identityService.GetUserId;
            var roles = identityService.Roles;
            var userName = identityService.GetUserName;
            var (isSuccess, errorMessage) =await  ExternalPaymentProcessAsync(request.cardNumber, request.cvv, request.cardHolderName, request.expirationDate, request.amount);
            if (!isSuccess)
            {
                return ServiceResult<CreatePaymentResponse>.Error("Payment processing failed", errorMessage, System.Net.HttpStatusCode.BadRequest);
            }
            var payment = new Repositories.Payment(identityService.GetUserId, request.orderCode, request.amount);
            payment.SetStatus(Status.Success);
            await context.Payments.AddAsync(payment);
            await context.SaveChangesAsync();
            return ServiceResult<CreatePaymentResponse>.SuccessAsOk(new CreatePaymentResponse
            {
                PaymentId = payment.Id,
                Status = true,
                ErrorMessage = null
            });
        }
        public async Task<(bool, string?)> ExternalPaymentProcessAsync(string cardNumber, string cvv, string cardHolderName, string expirationDate, decimal amount)
        {
            // Simulate external payment processing
            await Task.Delay(2000); // Simulate network delay
            return (true, null);

        }


    }
}
