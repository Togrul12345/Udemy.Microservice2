namespace Microservice.Basket.Data
{
    public class BasketItem
    {
        

        public Guid Id { get; set; }
        public string CourseName { get; set; }
        public decimal Price { get; set; }
        public string? ImgUrl { get; set; }
        public decimal? PriceByDiscountRate { get; set; }
        public BasketItem(Guid id, string courseName, decimal price, string? imgUrl)
        {
            Id = id;
            CourseName = courseName;
            Price = price;
            ImgUrl = imgUrl;
          
        }
    }
}
