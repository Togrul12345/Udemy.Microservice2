namespace Microservice.Catalog.Features
{
    public class FeatureDto
    {
        public int Duration { get; set; }
        public int Rating { get; set; }
        public string EducatorFullName { get; set; } = default!;
    }
}
