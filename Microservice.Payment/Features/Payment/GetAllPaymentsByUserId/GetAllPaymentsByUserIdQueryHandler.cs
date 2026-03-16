using MediatR;
using Microservice.Payment.Repositories;
using Microservice.Shared;
using Microservice.Shared.Services;

namespace Microservice.Payment.Features.Payment.GetAllPaymentsByUserId
{
    public class GetAllPaymentsByUserIdQueryHandler(AppDbContext context, IIdentityService identityService) : IRequestHandler<GetAllPaymentsByUserIdQuery, ServiceResult<List<GetAllPaymentsByUserIdResponse>>>
    {
        public async Task<ServiceResult<List<GetAllPaymentsByUserIdResponse>>> Handle(GetAllPaymentsByUserIdQuery request, CancellationToken cancellationToken)
        {
            var userId = identityService.GetUserId;
            var payments = context.Payments.Where(a => a.UserId == userId).ToList();
            var result = payments.Select(a => new GetAllPaymentsByUserIdResponse(a.Id, a.Amount, a.OrderCode, a.Created, a.Status));
           return ServiceResult<List<GetAllPaymentsByUserIdResponse>>.SuccessAsOk(result.ToList());
        }
    }
}
