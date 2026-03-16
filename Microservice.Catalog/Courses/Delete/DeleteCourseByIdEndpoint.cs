using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microservice.Shared.Extensions;

namespace Microservice.Catalog.Courses.Delete
{
    public record DeleteCourseByIdCommand(Guid id) : IService;
    public class DeleteCourseByIdCommandHandler(AppDbContext context) : IRequestHandler<DeleteCourseByIdCommand, ServiceResult>
    {
        public async Task<ServiceResult> Handle(DeleteCourseByIdCommand request, CancellationToken cancellationToken)
        {
            var course = await context.Courses.FindAsync(new object[] { request.id }, cancellationToken);
            if (course == null)
            {
                return ServiceResult.ErrorAsNotFound();
            }
            context.Courses.Remove(course);
            await context.SaveChangesAsync(cancellationToken);
            return ServiceResult.SuccessAsNoContent();
        }
    }
    public static class DeleteCourseByIdEndpoint
    {
        public static RouteGroupBuilder DeleteCourseByIdExt(this RouteGroupBuilder group)
        {
            group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new DeleteCourseByIdCommand(id));
                return result.ToResult();
            }).MapToApiVersion(1,0);
            return group;
        }
    }
}
