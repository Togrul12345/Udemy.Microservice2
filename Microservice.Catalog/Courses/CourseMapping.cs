using Microservice.Catalog.Courses.Create;
using Microservice.Catalog.Courses.Dtos;

namespace Microservice.Catalog.Courses
{
    public class CourseMapping:Profile
    {
        public CourseMapping()
        {
            CreateMap<CreateCourseCommand, Course>().ReverseMap();
            CreateMap<Course, CourseDto>().ReverseMap();
        
        }
    }
}
