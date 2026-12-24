using Stayora.Dtos.ReviewDtos;

namespace Stayora.Services.Abstract;

public interface IReviewInsightService
{
    Task<List<ReviewInsightRow>> GetOverviewAsync();
    Task<ReviewInsightDetail?> GetDetailAsync(string houseId);
    Task<AnalysisResult> AnalyzeAsync(string houseId, CancellationToken cancellationToken = default);
    Task<BulkAnalysisResult> AnalyzePendingAsync(int limit, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string houseId);
}