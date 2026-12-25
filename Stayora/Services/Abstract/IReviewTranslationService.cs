using Stayora.Dtos;

namespace Stayora.Services.Abstract;

public record ReviewTranslationResult(int Translated, long Remaining, AiFailure? Failure);

public interface IReviewTranslationService
{
    // Translates published reviews that have no translation yet, at most `limit` per call.
    Task<ReviewTranslationResult> TranslatePendingAsync(int limit, CancellationToken cancellationToken = default);
}