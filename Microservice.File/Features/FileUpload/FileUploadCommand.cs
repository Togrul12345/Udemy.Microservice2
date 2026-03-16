using Microservice.Shared;

namespace Microservice.File.Features.FileUpload
{
    public record FileUploadCommand(IFormFile file):IService<FileUploadCommandResult>;
    
}
