using Asp.Versioning.Builder;
using Microservice.File.Features.FileDelete;
using Microservice.File.Features.FileUpload;

namespace Microservice.File.Features
{
    public static class FileGroupEndpoint
    {
        public static void FileGroupExt(this WebApplication app, ApiVersionSet apiVersionSet)
        {
            app.MapGroup("api/v{version:apiVersion}/files").WithTags("Files").WithApiVersionSet(apiVersionSet).FileUploadEndpoint().DisableAntiforgery().FileDeleteEndpoint();
        }
    }
}
