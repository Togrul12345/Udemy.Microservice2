using System.Text.Json.Serialization;

namespace Microservice.Basket.Dtos
{
    public class BasketDto
    {
        [JsonIgnore] public Guid UserId { get; init; }
        public List<BasketItemDto> Items { get; set; }
        public BasketDto(Guid userId, List<BasketItemDto> items)
        {
            UserId = userId;
            Items = items;
        }

    };

}
