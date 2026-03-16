using Microservice.Shared;

namespace Microservice.Basket.Features.Basket.AddBasketItem
{
    public record AddBasketItemCommand(Guid CourseId,string CourseName, decimal CoursePrice, string ImageUrl) : IService;
    

}
