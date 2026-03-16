using Microservice.Catalog.Categories;
using Microservice.Catalog.Courses;

namespace Microservice.Catalog.Repository
{
    public static class SeedData
    {
        public static async Task SeedDataExt(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.AutoTransactionBehavior = Microsoft.EntityFrameworkCore.AutoTransactionBehavior.Never;
            if (!dbContext.Categories.Any())
            {
                dbContext.Categories.AddRange(new List<Category>
                {
                    new Category {Id=Guid.CreateVersion7(), Name = "Programming" },
                    new Category {Id=Guid.CreateVersion7(), Name = "Design" },
                    new Category {Id=Guid.CreateVersion7(), Name = "Marketing" }
                });
                await dbContext.SaveChangesAsync();
            }
            if (!dbContext.Courses.Any())
            {
                dbContext.Courses.AddRange(new List<Course>
                {
                    new Course {Id=Guid.CreateVersion7(), Name = "C# Programming", Description = "Learn C# programming from scratch.", Price = 99.99m, CategoryId = dbContext.Categories.FirstOrDefault(c => c.Name == "Programming").Id,UserId=Guid.CreateVersion7(),Feature=new Feature{ Duration=0,EducatorFullName="Unnown",Rating=0} },
                    new Course {Id=Guid.CreateVersion7(), Name = "Graphic Design", Description = "Master graphic design principles and tools.", Price = 79.99m, CategoryId = dbContext.Categories.FirstOrDefault(c => c.Name == "Design").Id,UserId=Guid.CreateVersion7(),Feature=new Feature{ Duration=0,EducatorFullName="Unnown",Rating=0} },
                    new Course {Id=Guid.CreateVersion7(), Name = "Digital Marketing", Description = "Discover effective digital marketing strategies.", Price = 89.99m, CategoryId = dbContext.Categories.FirstOrDefault(c => c.Name == "Marketing").Id,UserId=Guid.CreateVersion7() ,Feature=new Feature{ Duration=0,EducatorFullName="Unnown",Rating=0}}
                });
                dbContext.SaveChanges();
            }

        }
    }
}
