using Stayora.Dtos.ReviewDtos;

namespace Stayora.Services.Abstract;

public interface IReviewService
{
    Task<List<ResultReviewDto>> GetAllReviewsAsync();
    Task<GetByIdReviewDto?> GetByIdReviewAsync(string id);
    Task CreateReviewAsync(CreateReviewDto createReviewDto);
    Task<bool> UpdateReviewAsync(UpdateReviewDto updateReviewDto);
    Task<bool> DeleteReviewAsync(string id);
}