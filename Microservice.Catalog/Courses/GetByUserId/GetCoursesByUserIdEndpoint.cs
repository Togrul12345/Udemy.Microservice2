using Microservice.Catalog.Courses.Dtos;
using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microservice.Shared.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Microservice.Catalog.Courses.GetByUserId
{
    public record GetCoursesByUserIdQuery(Guid id) : IService<List<CourseDto>>;
    public class GetCoursesByUserIdQueryHandler(AppDbContext context, IMapper mapper) : IRequestHandler<GetCoursesByUserIdQuery, ServiceResult<List<CourseDto>>>
    {
        public async Task<ServiceResult<List<CourseDto>>> Handle(GetCoursesByUserIdQuery request, CancellationToken cancellationToken)
        {
            var courses = await context.Courses.Where(c => c.UserId == request.id).ToListAsync();
            if (courses == null || courses.Count == 0)
            {
                return ServiceResult<List<CourseDto>>.Error("No courses found for the specified user.", HttpStatusCode.NotFound);
            }
            var courseDtos = mapper.Map<List<CourseDto>>(courses);
            return ServiceResult<List<CourseDto>>.SuccessAsOk(courseDtos);
        }
    }
    public static class GetCoursesByUserIdEndpoint
    {
        public static RouteGroupBuilder MapGetCoursesByUserIdEndpoint(this RouteGroupBuilder group)
        {
            group.MapGet("/user/{userId:guid}", async (Guid userId, IMediator sender) =>
            {
                var result = await sender.Send(new GetCoursesByUserIdQuery(userId));
                return result.ToResult();
            }).MapToApiVersion(1,0).WithName("GetCoursesByUserId") ;
            return group;
        }
    }
}
