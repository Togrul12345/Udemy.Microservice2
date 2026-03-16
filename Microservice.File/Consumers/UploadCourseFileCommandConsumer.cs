using MassTransit;
using Microservice.Bus.Commands;
using Microservice.Bus.Events;
using Microsoft.Extensions.FileProviders;

namespace Microservice.File.Consumers
{
    public class UploadCourseFileCommandConsumer(IServiceProvider provider) : IConsumer<UploadCoursePictureCommand>
    {
        public async Task Consume(ConsumeContext<UploadCoursePictureCommand> context)
        {
            using (var scope = provider.CreateScope())
            {
                var fileProvider = scope.ServiceProvider.GetRequiredService<IFileProvider>();
                var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(context.Message.fileName)}";
                var fileUploadPath = Path.Combine(fileProvider.GetFileInfo("files").PhysicalPath!, newFileName);
               await System.IO.File.WriteAllBytesAsync(fileUploadPath, context.Message.picture);
                var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();
               await publishEndpoint.Publish(new UploadCourseImgEvent(context.Message.CourseId, $"files/{newFileName}"), context.CancellationToken);
            }
           
        }
    }
}
