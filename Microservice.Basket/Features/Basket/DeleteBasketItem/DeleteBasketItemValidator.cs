using FluentValidation;

namespace Microservice.Basket.Features.Basket.DeleteBasketItem
{
    public class DeleteBasketItemValidator:AbstractValidator<DeleteBasketItemCommand>
    {
        public DeleteBasketItemValidator()
        {
            RuleFor(a=>a.CourseId).NotEmpty().WithMessage("Course ID is required.");
        }
    }
}
