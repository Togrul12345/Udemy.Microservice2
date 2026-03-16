using MediatR;
using Microservice.Discount.Repository;
using Microservice.Shared;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Microservice.Discount.Features.Discounts.GetDiscountByCode
{
    public class GetDiscountByCodeQueryHandler(AppDbContext context) : IRequestHandler<GetDiscountByCodeQuery, ServiceResult<GetDiscountByCodeResult>>
    {
        public Task<ServiceResult<GetDiscountByCodeResult>> Handle(GetDiscountByCodeQuery request, CancellationToken cancellationToken)
        {
            var hasDiscount = context.Discounts.SingleOrDefault(a => a.Code == request.code);
            if (hasDiscount is null)
            {
                return Task.FromResult(ServiceResult<GetDiscountByCodeResult>.Error("There is no discount with given code", System.Net.HttpStatusCode.NotFound));
            }
            if(hasDiscount.Expired < DateTime.UtcNow)
            {
                return Task.FromResult(ServiceResult<GetDiscountByCodeResult>.Error("This discount is expired", System.Net.HttpStatusCode.BadRequest));
            }
            var result = new GetDiscountByCodeResult(hasDiscount.Rate,
                hasDiscount.Code);
            return Task.FromResult(ServiceResult<GetDiscountByCodeResult>.SuccessAsOk(result));

        }
    }
}
