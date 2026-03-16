using Microservice.Bus.Commands;
using Microservice.Catalog.Repository;
using Microservice.Shared;


namespace Microservice.Catalog.Courses.Create
{
    public class CreateCourseCommandHandler(AppDbContext context,IMapper mapper,IPublishEndpoint publishEndpint) : IRequestHandler<CreateCourseCommand, ServiceResult<Guid>>
    {
        public async Task<ServiceResult<Guid>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var categoryIdExist = context.Categories.Any(a => a.Id == request.CategoryId);
            if (!categoryIdExist)
            {
                return ServiceResult<Guid>.Error("Category not found.", $"Category with id {request.CategoryId} not found", System.Net.HttpStatusCode.NotFound);
            }
            var courseExist = context.Courses.Any(a => a.Name == request.Name);
            if(courseExist)
            {
                return ServiceResult<Guid>.Error("Course with the same name already exists.", $"Course in {request.Name} name already exist", System.Net.HttpStatusCode.BadRequest);
            }
            var course = mapper.Map<Course>(request);
            course.Id = Guid.CreateVersion7();
            course.Feature = new Feature
            {
                Duration = 10,
                EducatorFullName = "Unnown",
                Rating = 0
            };
           await context.Courses.AddAsync(course);
           await context.SaveChangesAsync(cancellationToken);
            if(request.Picture is not null)
            {
                using var stream = new MemoryStream();
                await request.Picture.CopyToAsync(stream, cancellationToken);
                var pictureAsArray = stream.ToArray();
                var uploadCoursePicture = new UploadCoursePictureCommand(course.Id, pictureAsArray,request.Picture.FileName);
               await publishEndpint.Publish(uploadCoursePicture, cancellationToken);
            }
            return ServiceResult<Guid>.SuccessAsCreated(course.Id, "Unnown");
        }
    }
}
