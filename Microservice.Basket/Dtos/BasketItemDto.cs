namespace Microservice.Basket.Dtos
{
    public class BasketItemDto
    {
        public Guid Id { get; set; }
        public string CourseName { get; set; }
        public decimal Price { get; set; }
        public string? ImgUrl { get; set; }
        public decimal? PriceByDiscountRate { get; set; }
    }
}
