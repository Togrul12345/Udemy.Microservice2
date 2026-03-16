using Microservice.Catalog.Courses;

namespace Microservice.Catalog.Features
{
    public class FeatureMapping:Profile
    {
        public FeatureMapping()
        {
            CreateMap<Feature, FeatureDto>().ReverseMap();
           
        }
    }
}
