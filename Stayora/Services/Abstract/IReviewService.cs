using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Services.Abstract;

public interface IReviewService
{
    Task<List<ResultReviewDto>> GetAllReviewsAsync(ReviewFilter filter = ReviewFilter.All);
    Task<GetByIdReviewDto?> GetByIdReviewAsync(string id);
    Task CreateReviewAsync(CreateReviewDto createReviewDto);   // misafir tarafı için
    Task<bool> DeleteReviewAsync(string id);
    Task<ReviewStatisticsDto> GetStatisticsAsync();

    // Moderasyon: sadece ilgili alanı değiştirir
    Task<bool> SetStatusAsync(string id, ReviewStatus status);
    Task<bool> SetActiveAsync(string id, bool isActive);
}