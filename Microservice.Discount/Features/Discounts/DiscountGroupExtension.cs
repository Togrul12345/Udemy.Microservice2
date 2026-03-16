using Asp.Versioning.Builder;
using Microservice.Discount.Features.Discounts.Create;
using Microservice.Discount.Features.Discounts.GetDiscountByCode;

namespace Microservice.Discount.Features.Discounts
{
    public static class DiscountGroupExtension
    {
        public static void CreateDiscountGroupExt(this WebApplication app, ApiVersionSet apiVersionSet)
        {
            app.MapGroup("api/v{version:apiVersion}/discounts").WithTags("Discount").WithApiVersionSet(apiVersionSet).CreateDiscountEndpointExt().GetDiscountByCodeEndpointExt().RequireAuthorization("Password");
        }
    }
}
