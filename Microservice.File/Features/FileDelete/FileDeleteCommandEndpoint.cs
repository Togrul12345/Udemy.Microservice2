using MediatR;
using Microservice.Shared.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.File.Features.FileDelete
{
    public static class FileDeleteCommandEndpoint
    {
        public static RouteGroupBuilder FileDeleteEndpoint(this RouteGroupBuilder group)
        {
            group.MapDelete("/", async ([FromBody]FileDeleteCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return result.ToResult();
            }).MapToApiVersion(1, 0);
            return group;
        }
    }
}
