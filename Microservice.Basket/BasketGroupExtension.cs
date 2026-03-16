using Asp.Versioning.Builder;
using Microservice.Basket.Features.Basket.AddBasketItem;
using Microservice.Basket.Features.Basket.ApplyDiscount;
using Microservice.Basket.Features.Basket.DeleteBasketItem;
using Microservice.Basket.Features.Basket.GetBasketItem;
using Microservice.Basket.Features.Basket.RemoveDiscount;

namespace Microservice.Basket
{
    public static class BasketGroupExtension
    {
        public static void CreateBasketGroupExt(this WebApplication app, ApiVersionSet apiVersionSet)
        {
            app.MapGroup("api/v{version:apiVersion}/Baskets").WithApiVersionSet(apiVersionSet).WithTags("Basket").AddBasketItemEndpointExt().DeleteBasketItemEndpointItemExt().GetBasketItemEndpointExt().ApplyDiscountCommandEndpointExt().RemoveDiscountCommandEndpointExt().RequireAuthorization("Password");
        }
    }
}
