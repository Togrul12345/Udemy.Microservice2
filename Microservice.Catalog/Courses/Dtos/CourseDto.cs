using Microservice.Catalog.Categories;
using Microservice.Catalog.Dtos;
using Microservice.Catalog.Features;

namespace Microservice.Catalog.Courses.Dtos
{
    public class CourseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public string? Picture { get; set; }
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public CategoryDto Category { get; set; } = default!;
        public FeatureDto Feature { get; set; } = default!;
    }
}
