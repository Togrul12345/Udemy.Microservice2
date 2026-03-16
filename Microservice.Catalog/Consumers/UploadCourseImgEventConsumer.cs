using Microservice.Bus.Commands;
using Microservice.Bus.Events;
using Microservice.Catalog.Repository;

namespace Microservice.Catalog.Consumers
{
    public class UploadCourseImgEventConsumer(IServiceProvider serviceProvider) : IConsumer<UploadCourseImgEvent>
    {
        public async Task Consume(ConsumeContext<UploadCourseImgEvent> context)
        {
           using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
           var course= dbContext.Courses.Find(context.Message.courseId);
            if (course == null)
            {
                throw new NotImplementedException();
            }
            course.Picture = context.Message.fileName;
           await dbContext.SaveChangesAsync();
        }
    }
}
