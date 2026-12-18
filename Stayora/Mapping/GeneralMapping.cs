using AutoMapper;
using Stayora.Dtos.AmenityDtos;
using Stayora.Dtos.CategoryDtos;
using Stayora.Dtos.DistrictDtos;
using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
        CreateMap<Category, ResultCategoryDto>();
        CreateMap<Category, GetByIdCategoryDto>();
        CreateMap<GetByIdCategoryDto, UpdateCategoryDto>();

        CreateMap<CreateDistrictDto, District>();
        CreateMap<UpdateDistrictDto, District>();
        CreateMap<District, ResultDistrictDto>();
        CreateMap<District, GetByIdDistrictDto>();
        CreateMap<GetByIdDistrictDto, UpdateDistrictDto>();

        CreateMap<CreateAmenityDto, Amenity>();
        CreateMap<UpdateAmenityDto, Amenity>();
        CreateMap<Amenity, ResultAmenityDto>();
        CreateMap<Amenity, GetByIdAmenityDto>();
        CreateMap<GetByIdAmenityDto, UpdateAmenityDto>();

        CreateMap<CreateHouseDto, House>();
        CreateMap<UpdateHouseDto, House>();
        CreateMap<House, ResultHouseDto>();
        CreateMap<House, GetByIdHouseDto>();

        CreateMap<CreateReviewDto, Review>();
        CreateMap<Review, ResultReviewDto>();
        CreateMap<Review, GetByIdReviewDto>();
    }
}