using Microservice.Catalog.Courses.Dtos;
using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microservice.Shared.Extensions;

namespace Microservice.Catalog.Courses.GetById
{
    public record GetCourseByIdQuery(Guid id) : IService<CourseDto>
    {
    }
    public class GetCourseByIdQueryHandler(AppDbContext context, IMapper mapper) : IRequestHandler<GetCourseByIdQuery, ServiceResult<CourseDto>>
    {
        public async Task<ServiceResult<CourseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            var course = await context.Courses.FindAsync(request.id);
            if (course is null)
            {
                return ServiceResult<CourseDto>.Error("Course not found.", $"Course with id {request.id} not found", System.Net.HttpStatusCode.NotFound);
            }
            var category = await context.Categories.FindAsync(course.CategoryId);
            if (category is not null)
            {
                course.Category = category;
            }
            var dto = mapper.Map<CourseDto>(course);
            return ServiceResult<CourseDto>.SuccessAsOk(dto);
        }
    }
    public static class GetCourseByIdEndpoint
    {
        public static RouteGroupBuilder GetCourseByIdExt(this RouteGroupBuilder group)
        {
            group.MapGet("/{id:guid}", async (IMediator mediator, Guid id) =>
            {
                var result = await mediator.Send(new GetCourseByIdQuery(id));
                return result.ToResult();
            }).MapToApiVersion(1,0);
            return group;
        }
    }
}
