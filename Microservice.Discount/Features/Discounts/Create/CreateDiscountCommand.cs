using Microservice.Shared;

namespace Microservice.Discount.Features.Discounts.Create
{
    public record CreateDiscountCommand( float rate, string code, DateTime created, DateTime expired) : IService;

}
