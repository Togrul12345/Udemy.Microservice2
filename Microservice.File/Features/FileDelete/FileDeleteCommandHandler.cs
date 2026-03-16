using MediatR;
using Microservice.Shared;
using Microsoft.Extensions.FileProviders;

namespace Microservice.File.Features.FileDelete
{
    public class FileDeleteCommandHandler(IFileProvider fileProvider) : IRequestHandler<FileDeleteCommand, ServiceResult>
    {
        public async Task<ServiceResult> Handle(FileDeleteCommand request, CancellationToken cancellationToken)
        {
            var fileInfo = fileProvider.GetFileInfo(Path.Combine("files", request.FileName));
            if (!fileInfo.Exists)
            {
                return ServiceResult.Error("File not found.", System.Net.HttpStatusCode.NotFound);
            }
            var filePath = fileInfo.PhysicalPath;
            System.IO.File.Delete(filePath!);
            return ServiceResult.SuccessAsNoContent();
        }
    }
}
