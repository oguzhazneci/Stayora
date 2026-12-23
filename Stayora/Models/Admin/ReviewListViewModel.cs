using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReviewDtos;

namespace Stayora.Models.Admin;

public record ReviewListViewModel(ReviewListQuery Query, List<ReviewListItemDto> Reviews, List<HouseListItemDto> Houses);