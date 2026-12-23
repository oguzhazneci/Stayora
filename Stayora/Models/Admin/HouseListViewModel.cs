using Stayora.Dtos.CategoryDtos;
using Stayora.Dtos.DistrictDtos;
using Stayora.Dtos.HouseDtos;

namespace Stayora.Models.Admin;

public record HouseListViewModel(HouseListQuery Query, List<HouseListItemDto> Houses, List<ResultCategoryDto> Categories, List<ResultDistrictDto> Districts);