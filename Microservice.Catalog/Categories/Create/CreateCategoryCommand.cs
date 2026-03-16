using Amazon.Runtime.Internal;
using MediatR;
using Microservice.Shared;

namespace Microservice.Catalog.Categories.Create
{
    public record CreateCategoryCommand(string Name):IService<CategoryCommandResult>
    {
    }
}
