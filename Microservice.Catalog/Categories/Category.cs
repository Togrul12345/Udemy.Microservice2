using Microservice.Catalog.Courses;
using Microservice.Catalog.Repository;

namespace Microservice.Catalog.Categories
{
    public class Category:BaseEntity
    {
        public string Name { get; set; } = default!;
        public List<Course>? Courses { get; set; }
    }
}
