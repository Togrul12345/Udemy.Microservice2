using FluentValidation;

namespace Microservice.Basket.Features.Basket.AddBasketItem
{
    public class AddBasketItemCommandValidator:AbstractValidator<AddBasketItemCommand>
    {
        public AddBasketItemCommandValidator()
        {
            RuleFor(x => x.CourseId).NotEmpty().WithMessage("Course ID is required.");
            RuleFor(x=>x.CourseName).NotEmpty().WithMessage("Course Name is required.");
            RuleFor(a=>a.CoursePrice).GreaterThan(0).WithMessage("Course Price must be greater than zero.");
            RuleFor(a=>a.ImageUrl).NotEmpty().WithMessage("Course ImageUrl is required.");
        }
    }
}
