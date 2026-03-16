using Microservice.Shared;

namespace Microservice.File.Features.FileDelete
{
    public record FileDeleteCommand(string FileName):IService;
    
}
