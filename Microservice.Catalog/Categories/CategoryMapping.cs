using AutoMapper;
using Microservice.Catalog.Dtos;

namespace Microservice.Catalog.Categories
{
    public class CategoryMapping:Profile
    {
        public CategoryMapping()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();
        }
    }
}
