using Microservice.Catalog.Categories.Create;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.Catalog.Courses.Create
{
    public static class CreateCourseEndpoint
    {
        public static RouteGroupBuilder CreateCourseEndpointItemExt(this RouteGroupBuilder group)
        {
            group.MapPost("", async ([FromForm]CreateCourseCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return result.ToResult();
            }).MapToApiVersion(1,0).AddEndpointFilter<ValidationFilter<CreateCourseCommand>>();
            return group;
        }
    }
}
