using MediatR;
using Microservice.Shared.Extensions;

namespace Microservice.File.Features.FileUpload
{
    public static class FileUploadCommandEndpoint
    {
        public static RouteGroupBuilder FileUploadEndpoint(this RouteGroupBuilder group)
        {
            group.MapPost("/upload", async (IFormFile file, IMediator mediator) =>
            {
                var result = await mediator.Send(new FileUploadCommand(file));
                return result.ToResult();
            }).MapToApiVersion(1, 0);
            return group;
        }
    }
}
