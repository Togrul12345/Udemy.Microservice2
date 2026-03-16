using MediatR;
using Microservice.Shared;
using Microsoft.Extensions.FileProviders;

namespace Microservice.File.Features.FileUpload
{
    public class FileUploadCommandHandler(IFileProvider fileProvider) : IRequestHandler<FileUploadCommand, ServiceResult<FileUploadCommandResult>>
    {
        public async Task<ServiceResult<FileUploadCommandResult>> Handle(FileUploadCommand request, CancellationToken cancellationToken)
        {
            if(request.file == null || request.file.Length == 0)
            {
                return ServiceResult<FileUploadCommandResult>.Error("No file uploaded.",System.Net.HttpStatusCode.BadRequest);
            }
            var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(request.file.FileName)}";
            var fileUploadPath=Path.Combine(fileProvider.GetFileInfo("files").PhysicalPath!, newFileName);
            using var stream = new FileStream(fileUploadPath, FileMode.Create);
            request.file.CopyTo(stream);
            var result = new FileUploadCommandResult(newFileName, fileUploadPath, request.file.FileName);
            return ServiceResult<FileUploadCommandResult>.SuccessAsCreated(result,fileUploadPath);

        }
    }
}
