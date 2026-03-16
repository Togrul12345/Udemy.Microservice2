using MassTransit;
using MediatR;
using Microservice.Discount.Repository;
using Microservice.Shared;
using Microservice.Shared.Services;

namespace Microservice.Discount.Features.Discounts.Create
{
    public class CreateDiscountCommandHandler(AppDbContext context, IIdentityService identityService) : IRequestHandler<CreateDiscountCommand, ServiceResult>
    {
        public async Task<ServiceResult> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            var hasUser = context.Discounts.FirstOrDefault(a => a.UserId == identityService.GetUserId && a.Code == request.code);
            if (hasUser is not null)
            {
                return ServiceResult.Error("Given UserId and code are exist", System.Net.HttpStatusCode.BadRequest);
            }
            var discount = new Discount
            {
                Id = Guid.CreateVersion7(),
                UserId = identityService.GetUserId,
                Code = request.code,
                Created = request.created,
                Expired = request.expired,
                Rate = request.rate
            };
            await context.Discounts.AddAsync(discount);
            await context.SaveChangesAsync();
            return ServiceResult.SuccessAsNoContent();
        }
    }
}
