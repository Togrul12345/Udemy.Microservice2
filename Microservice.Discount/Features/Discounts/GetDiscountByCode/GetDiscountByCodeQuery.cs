using Microservice.Shared;

namespace Microservice.Discount.Features.Discounts.GetDiscountByCode
{
    public record GetDiscountByCodeQuery(string code):IService<GetDiscountByCodeResult>;
    
}
