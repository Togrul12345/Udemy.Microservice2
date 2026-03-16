using FluentValidation;
using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;
using Microsoft.EntityFrameworkCore;

namespace Microservice.Catalog.Courses.Update
{
    public record UpdateCourseCommand(Guid Id, string Name, string Description, decimal Price, string Picture, Guid CategoryId) : IService
    {
    }
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, ServiceResult>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public UpdateCourseCommandHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ServiceResult> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Courses.FindAsync(new object[] { request.Id }, cancellationToken);
            if (course == null)
            {
                return ServiceResult.Error("Course not found.", $"Course with id {request.Id} not found", System.Net.HttpStatusCode.NotFound);
            }
            var categoryIdExist = await _context.Categories.AnyAsync(a => a.Id == request.CategoryId, cancellationToken);
            if (!categoryIdExist)
            {
                return ServiceResult.Error("Category not found.", $"Category with id {request.CategoryId} not found", System.Net.HttpStatusCode.NotFound);
            }
            var courseExist = await _context.Courses.AnyAsync(a => a.Name == request.Name && a.Id != request.Id, cancellationToken);
            if (courseExist)
            {
                return ServiceResult.Error("Course with the same name already exists.", $"Course in {request.Name} name already exist", System.Net.HttpStatusCode.BadRequest);
            }
            course.Name = request.Name;
            course.Description = request.Description;
            course.Price = request.Price;
            course.Picture = request.Picture;
            course.CategoryId = request.CategoryId;
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceResult.SuccessAsNoContent();
        }
    }
    public static class UpdateCourseEndpoint
    {
        public static RouteGroupBuilder UpdateCourseExt(this RouteGroupBuilder group)
        {
            group.MapPut("/", async (IMediator mediator, UpdateCourseCommand command) =>
            {

                var result = await mediator.Send(command);
                return result.ToResult();
            }).MapToApiVersion(1,0).AddEndpointFilter<ValidationFilter<UpdateCourseCommand>>();
            return group;
        }
    }
    public class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
    {
        public UpdateCourseCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Course ID is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Course name is required.")
                .MaximumLength(100).WithMessage("Course name must not exceed 100 characters.");
            RuleFor(x => x.Description).MaximumLength(500).WithMessage("Course description must not exceed 500 characters.");
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage("Course price must be a non-negative value.");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Category ID is required.");

        }
    }
}