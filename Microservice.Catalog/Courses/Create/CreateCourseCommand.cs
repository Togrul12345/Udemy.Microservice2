using Microservice.Shared;

namespace Microservice.Catalog.Courses.Create
{
    public record CreateCourseCommand(string Name, string Description, decimal Price,IFormFile? Picture, Guid CategoryId) : IService<Guid>
    {
    }
}
