using Microservice.Shared;

namespace Microservice.Basket.Features.Basket.DeleteBasketItem
{
    public record DeleteBasketItemCommand(Guid CourseId):IService;
   
}
