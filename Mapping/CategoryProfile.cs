using AutoMapper;
using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Application.DTOs.Categories;
using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Application.Mapping;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryAdminDto>();
        CreateMap<Category, CategoryPublicDto>();

        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}
