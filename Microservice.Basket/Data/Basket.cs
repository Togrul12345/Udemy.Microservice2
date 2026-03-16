

namespace Microservice.Basket.Data
{
    public class Basket
    {
        public Guid UserId { get; init; }
        public List<BasketItem> Items { get; set; }
        public Basket(Guid userId, List<BasketItem> items)
        {
            UserId = userId;
            Items = items;

        }
        public float? DiscountRate { get; set; }
        public string? Coupon { get; set; }
        public decimal TotalPrice => Items.Sum(a => a.Price);
        public bool IsApplyDiscountRate => DiscountRate > 0 && !string.IsNullOrEmpty(Coupon);
        public decimal? TotalPriceWithDiscount => !IsApplyDiscountRate ? null : Items.Sum(a => a.PriceByDiscountRate);
        public void ApplyNewDiscountRate(float discountRate, string coupon)
        {
            Coupon = coupon;
            DiscountRate = discountRate;
            foreach (var item in Items)
            {
                item.PriceByDiscountRate = item.Price * (decimal)(1 - discountRate);
            }
        }
        public void ApplyAvailableDiscount()
        {
            foreach (var item in Items)
            {
                item.PriceByDiscountRate = item.Price * (decimal)(1 - DiscountRate);
            }
        }
        public void ClearDiscount()
        {
            Coupon = null;
            DiscountRate = null;
            foreach (var item in Items)
            {
                item.PriceByDiscountRate = null;
            }
        }



    }
}
