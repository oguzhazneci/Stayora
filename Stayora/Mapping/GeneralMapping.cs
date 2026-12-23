using AutoMapper;
using Stayora.Dtos.AmenityDtos;
using Stayora.Dtos.CategoryDtos;
using Stayora.Dtos.CustomerDtos;
using Stayora.Dtos.DistrictDtos;
using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<CreateCategoryDto, Category>().ForMember(d => d.CategoryName, o => o.MapFrom(s => s.LocalizedName)).ForMember(d => d.Description, o => o.MapFrom(s => s.LocalizedDescription));
        CreateMap<UpdateCategoryDto, Category>().IncludeBase<CreateCategoryDto, Category>(); CreateMap<Category, ResultCategoryDto>();
        CreateMap<Category, GetByIdCategoryDto>();
        CreateMap<GetByIdCategoryDto, UpdateCategoryDto>();

        CreateMap<CreateDistrictDto, District>().ForMember(d => d.DistrictName, o => o.MapFrom(s => s.LocalizedName)).ForMember(d => d.Description, o => o.MapFrom(s => s.LocalizedDescription));
        CreateMap<UpdateDistrictDto, District>().IncludeBase<CreateDistrictDto, District>();
        CreateMap<District, ResultDistrictDto>();
        CreateMap<District, GetByIdDistrictDto>();
        CreateMap<GetByIdDistrictDto, UpdateDistrictDto>();

        CreateMap<CreateAmenityDto, Amenity>().ForMember(d => d.AmenityName, o => o.MapFrom(s => s.LocalizedName));
        CreateMap<UpdateAmenityDto, Amenity>().IncludeBase<CreateAmenityDto, Amenity>();
        CreateMap<Amenity, ResultAmenityDto>();
        CreateMap<Amenity, GetByIdAmenityDto>();
        CreateMap<GetByIdAmenityDto, UpdateAmenityDto>();

        CreateMap<CreateHouseDto, House>().ForMember(d => d.Title, o => o.MapFrom(s => s.LocalizedTitle)).ForMember(d => d.Description, o => o.MapFrom(s => s.LocalizedDescription)).ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.Images.FirstOrDefault())); CreateMap<UpdateHouseDto, House>().IncludeBase<CreateHouseDto, House>();
        CreateMap<House, ResultHouseDto>();
        CreateMap<House, GetByIdHouseDto>();
        CreateMap<GetByIdHouseDto, UpdateHouseDto>();

        CreateMap<CreateCustomerDto, AppUser>();
        CreateMap<UpdateCustomerDto, AppUser>().IncludeBase<CreateCustomerDto, AppUser>();
        CreateMap<AppUser, UpdateCustomerDto>().ForMember(d => d.CustomerId, o => o.MapFrom(s => s.AppUserId));

        CreateMap<CreateReviewDto, Review>();
        CreateMap<Review, ResultReviewDto>();
        CreateMap<Review, GetByIdReviewDto>();
    }
}