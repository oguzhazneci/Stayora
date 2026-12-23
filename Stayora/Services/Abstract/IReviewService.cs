using Stayora.Dtos;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Services.Abstract;

public interface IReviewService
{
    Task<List<ReviewListItemDto>> GetReviewListAsync(ReviewListQuery query);
    Task<ReviewStatisticsDto> GetStatisticsAsync();
    Task<IReadOnlyList<RuleViolation>> CreateReviewAsync(CreateReviewDto dto);
    Task<ModerationOutcome> ChangeStatusAsync(string id, ReviewStatus target);
    Task<ModerationOutcome> SetVisibilityAsync(string id, bool isActive);
    Task<bool> DeleteReviewAsync(string id);
}