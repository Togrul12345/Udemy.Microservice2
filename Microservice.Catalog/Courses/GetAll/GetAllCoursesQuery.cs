using Microservice.Catalog.Courses.Dtos;
using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microservice.Shared.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Microservice.Catalog.Courses.GetAll
{
    public record GetAllCoursesQuery : IService<List<CourseDto>>
    {
    }
    public class GetAllCoursesQueryHandler(AppDbContext context, IMapper mapper) : IRequestHandler<GetAllCoursesQuery, ServiceResult<List<CourseDto>>>
    {
        public async Task<ServiceResult<List<CourseDto>>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
        {
            var courses =await context.Courses.ToListAsync(cancellationToken);
            var categories =await context.Categories.ToListAsync(cancellationToken);
            foreach (var course in courses)
            {
                var category = categories.First(a => a.Id == course.CategoryId);
                if (category != null)
                {
                    course.Category = category;
                }
            }
            var dtos = mapper.Map<List<CourseDto>>(courses);
            return ServiceResult<List<CourseDto>>.SuccessAsOk(dtos);
        }
    }
    public static class GetAllCoursesEndpoint
    {
        public static RouteGroupBuilder GetAllCoursesExt(this RouteGroupBuilder group)
        {
            group.MapGet("/", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllCoursesQuery());
                return result.ToResult();
            }).MapToApiVersion(1,0);
            return group;
        }
    }
}
