using AutoMapper;
using Stayora.Dtos.CategoryDtos;
using Stayora.Dtos.CityDtos;
using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReviewDtos;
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
        CreateMap<GetByIdCategoryDto, UpdateCategoryDto>();   // güncelleme formunu doldurmak için

        // City
        CreateMap<CreateCityDto, City>();
        CreateMap<UpdateCityDto, City>();
        CreateMap<City, ResultCityDto>();
        CreateMap<City, GetByIdCityDto>();
        CreateMap<GetByIdCityDto, UpdateCityDto>();   // güncelleme formunu doldurmak için

        // House
        CreateMap<CreateHouseDto, House>();
        CreateMap<UpdateHouseDto, House>();
        CreateMap<House, ResultHouseDto>();
        CreateMap<House, GetByIdHouseDto>();

        // Review (güncelleme yok: denetim 6.4'teki hedefli metotlarla)
        CreateMap<CreateReviewDto, Review>();
        CreateMap<Review, ResultReviewDto>();
        CreateMap<Review, GetByIdReviewDto>();
    }
}