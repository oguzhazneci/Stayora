using Stayora.Dtos.AmenityDtos;
using Stayora.Dtos.CategoryDtos;
using Stayora.Dtos.DistrictDtos;

namespace Stayora.Models.Admin;

public record HouseFormOptions(List<ResultCategoryDto> Categories, List<ResultDistrictDto> Districts, List<ResultAmenityDto> Amenities);