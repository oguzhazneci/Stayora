using Stayora.Dtos.ReviewDtos;

namespace Stayora.Models.Admin;

public record ReviewListViewModel(ReviewFilter Filter, List<ResultReviewDto> Reviews);