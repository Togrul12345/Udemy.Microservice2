
using Microservice.Catalog.Categories.Create;
using Microservice.Catalog.Dtos;
using Microservice.Catalog.Repository;
using Microservice.Shared;
using Microservice.Shared.Extensions;
using Microservice.Shared.Filter;
using Microsoft.EntityFrameworkCore;

namespace Microservice.Catalog.Categories.GetAll
{


    public record GetAllCategoryQuery : IRequest<ServiceResult<List<CategoryDto>>>
    {
    }
    public class GetAllCategoryQueryHandler(AppDbContext context,IMapper mapper) : IRequestHandler<GetAllCategoryQuery, ServiceResult<List<CategoryDto>>>
    {
        public async Task<ServiceResult<List<CategoryDto>>> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
        {
            var categories=mapper.Map<List<CategoryDto>>(await context.Categories.ToListAsync(cancellationToken));
            return ServiceResult<List<CategoryDto>>.SuccessAsOk(categories);
        }
    }

    public static class GetAllCategoryEndpoint
    {
        public static RouteGroupBuilder GetAllCategoriesExt(this RouteGroupBuilder group)
        {
            group.MapGet("/", async ( IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllCategoryQuery());
                return result.ToResult();
            }).MapToApiVersion(1,0);
            return group;
        }
    }
}
