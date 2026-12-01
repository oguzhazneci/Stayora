using AutoMapper;
using Stayora.Dtos.CategoryDtos;
using Stayora.Dtos.CityDtos;
using Stayora.Dtos.HouseDtos;
using Stayora.Entities;

namespace Stayora.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        // Category
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
        CreateMap<Category, ResultCategoryDto>();
        CreateMap<Category, GetByIdCategoryDto>();

        // City
        CreateMap<CreateCityDto, City>();
        CreateMap<UpdateCityDto, City>();
        CreateMap<City, ResultCityDto>();
        CreateMap<City, GetByIdCityDto>();

        // House
        CreateMap<CreateHouseDto, House>();
        CreateMap<UpdateHouseDto, House>();
        CreateMap<House, ResultHouseDto>();
        CreateMap<House, GetByIdHouseDto>();
    }
}