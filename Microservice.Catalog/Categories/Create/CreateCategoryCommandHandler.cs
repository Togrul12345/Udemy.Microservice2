
using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microsoft.EntityFrameworkCore;

namespace Microservice.Catalog.Categories.Create
{
    public class CreateCategoryCommandHandler(AppDbContext context) : IRequestHandler<CreateCategoryCommand, ServiceResult<CategoryCommandResult>>
    {
        public async Task<ServiceResult<CategoryCommandResult>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var exist = await context.Categories.AnyAsync(a => a.Name == request.Name);
            if (exist)
            {
                return ServiceResult<CategoryCommandResult>.Error("Category with the same name already exists.", $"Category in {request.Name} name already exist", System.Net.HttpStatusCode.BadRequest);
            }
            var newCategory = new Category
            {
                Id = Guid.CreateVersion7(),
                Name = request.Name
            };
            await context.Categories.AddAsync(newCategory, cancellationToken);
            await context.SaveChangesAsync();
            return ServiceResult<CategoryCommandResult>.SuccessAsCreated(new CategoryCommandResult(newCategory.Id), "Unnown");
        }
    }
}
