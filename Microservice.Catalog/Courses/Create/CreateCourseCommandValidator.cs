using FluentValidation;

namespace Microservice.Catalog.Courses.Create
{
    public class CreateCourseCommandValidator:AbstractValidator<CreateCourseCommand>
        
    {
        public CreateCourseCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Course name is required.")
                .MaximumLength(100).WithMessage("Course name must not exceed 100 characters.");
            RuleFor(x => x.Description).MaximumLength(500).WithMessage("Course description must not exceed 500 characters.");
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage("Course price must be a non-negative value.");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Category ID is required.");
        }
    }
}
