using Asp.Versioning.Builder;
using Microservice.Catalog.Categories.Create;
using Microservice.Catalog.Categories.GetAll;
using Microservice.Catalog.Categories.GetById;

namespace Microservice.Catalog.Categories
{
    public static class CategoryGroupExtension
    {
        public static void CreateCategoryGroupExt(this WebApplication app,ApiVersionSet apiVersionSet)
        {
            app.MapGroup("api/v{version:apiVersion}/categories").WithApiVersionSet(apiVersionSet).WithTags("Category").CreateCategoryEndpointItemExt().GetAllCategoriesExt().GetCategoryByIdExt();
        }
    }
}
