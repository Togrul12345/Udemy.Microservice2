using MediatR;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.Catalog.Categories.Create
{
    public static class CreateCategoryEndpoint
    {
        public static RouteGroupBuilder CreateCategoryEndpointItemExt(this RouteGroupBuilder group)
        {
            group.MapPost("/", async (CreateCategoryCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return result.ToResult();
            }).MapToApiVersion(1,0).AddEndpointFilter<ValidationFilter<CreateCategoryCommand>>();
            return group;
        }
    }
}
