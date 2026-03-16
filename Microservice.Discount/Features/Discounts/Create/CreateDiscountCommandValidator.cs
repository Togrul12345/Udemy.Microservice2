using FluentValidation;

namespace Microservice.Discount.Features.Discounts.Create
{
    public class CreateDiscountCommandValidator : AbstractValidator<CreateDiscountCommand>
    {
        public CreateDiscountCommandValidator()
        {
            RuleFor(a => a.code).Length(10).WithMessage("Code must be 10 character");
            RuleFor(a => a.rate).NotNull().NotEmpty().WithMessage("{Property} cant be null");
            RuleFor(a => a.created).NotEmpty().NotNull().WithMessage("{Property}cant be null");
            RuleFor(a => a.expired).NotEmpty().NotNull().WithMessage("{Property}cant be null");
        }
    }
}
