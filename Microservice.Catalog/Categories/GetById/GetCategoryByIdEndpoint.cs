
using Microservice.Catalog.Categories.GetAll;
using Microservice.Catalog.Dtos;
using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microservice.Shared.Extensions;

namespace Microservice.Catalog.Categories.GetById
{
    public record GetCategoryByIdQuery(Guid Id) : IRequest<ServiceResult<CategoryDto>>;
    public class GetCategoryByIdQueryHandler(AppDbContext context) : IRequestHandler<GetCategoryByIdQuery, ServiceResult<CategoryDto>>
    {
        public async Task<ServiceResult<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var categoryExist =await context.Categories.FindAsync(request.Id);
            if(categoryExist is null)
            {
                return ServiceResult<CategoryDto>.Error("Category not found.", $"Category with id {request.Id} not found", System.Net.HttpStatusCode.NotFound);
            }
            return ServiceResult<CategoryDto>.SuccessAsOk(new CategoryDto
            {
                Id = categoryExist.Id,
                Name = categoryExist.Name
            });
        }
    }

    public static class GetCategoryByIdEndpoint
    {
        public static RouteGroupBuilder GetCategoryByIdExt(this RouteGroupBuilder group)
        {
            group.MapGet("/{id:guid}", async (IMediator mediator,Guid id) =>
            {
                var result = await mediator.Send(new GetCategoryByIdQuery(id));
                return result.ToResult();
            }).MapToApiVersion(1,0);
            return group;
        }
    }
}
