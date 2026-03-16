using FluentValidation;

namespace Microservice.Basket.Features.Basket.ApplyDiscount
{
    public class ApplyDiscountCommandValidator:AbstractValidator<ApplyDiscountCommand>
    {
        public ApplyDiscountCommandValidator()
        {
            RuleFor(x => x.coupon).NotEmpty().WithMessage("Coupon code cannot be empty.");
            RuleFor(x => x.discountRate).GreaterThan(0).WithMessage("Discount rate must be greater than 0.");
        }
    }
}
