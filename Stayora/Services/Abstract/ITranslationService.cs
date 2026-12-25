using Stayora.Dtos;

namespace Stayora.Services.Abstract;

public interface ITranslationService
{
    Task<AiResult<IReadOnlyList<TranslatedText>>> TranslateAsync(IReadOnlyList<TranslationSource> sources, CancellationToken cancellationToken = default);
}
