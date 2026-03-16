using Microservice.Shared;

namespace Microservice.Basket.Features.Basket.ApplyDiscount
{
    public record ApplyDiscountCommand(string coupon,float discountRate):IService
    {
    }
}
