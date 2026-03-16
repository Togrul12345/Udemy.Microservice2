using MediatR;
using Microservice.Payment.Repositories;
using Microservice.Shared;
using Order.Domain.Entities;

namespace Microservice.Payment.Features.Payment.GetPaymentStatus
{
    public class GetPaymentStatusQueryHandler(AppDbContext context) : IRequestHandler<GetPaymentStatusQuery, ServiceResult<GetPaymentStatusResponse>>
    {
        public async Task<ServiceResult<GetPaymentStatusResponse>> Handle(GetPaymentStatusQuery request, CancellationToken cancellationToken)
        {
            var payment = context.Payments.FirstOrDefault(p => p.OrderCode == request.orderCode);
            if (payment == null)
            {
                return ServiceResult<GetPaymentStatusResponse>.Error("Payment not found for the given order code", System.Net.HttpStatusCode.NotFound);
            }
            return new ServiceResult<GetPaymentStatusResponse>
            {
                Status = System.Net.HttpStatusCode.OK,
                Data = new GetPaymentStatusResponse(payment.Id, IsPaid: payment.Status == Status.Success)

            };

        }
    }
}
