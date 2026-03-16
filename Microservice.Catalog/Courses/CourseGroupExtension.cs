using Asp.Versioning.Builder;
using Microservice.Catalog.Categories.Create;
using Microservice.Catalog.Courses.Create;
using Microservice.Catalog.Courses.Delete;
using Microservice.Catalog.Courses.GetAll;
using Microservice.Catalog.Courses.GetById;
using Microservice.Catalog.Courses.GetByUserId;
using Microservice.Catalog.Courses.Update;

namespace Microservice.Catalog.Courses
{
    public static class CourseGroupExtension
    {
        public static void CreateCourseGroupExt(this WebApplication app,ApiVersionSet apiVersionSet)
        {
            app.MapGroup("api/v{version:apiVersion}/courses").WithTags("Course").WithApiVersionSet(apiVersionSet).CreateCourseEndpointItemExt().GetAllCoursesExt().GetCourseByIdExt().UpdateCourseExt().DeleteCourseByIdExt().MapGetCoursesByUserIdEndpoint().DisableAntiforgery();
        }
    }
}
