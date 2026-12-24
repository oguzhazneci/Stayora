using Stayora.Dtos;

namespace Stayora.Services.Abstract;

public interface IAiTextService
{
    bool IsAvailable { get; }
    AiHealth Health { get; }

    // The schema is a plain object in Gemini's schema format (type names in upper case: OBJECT, STRING, INTEGER, ...).
    Task<AiResult<T>> GenerateJsonAsync<T>(string instruction, string prompt, object schema, TimeSpan? timeout = null, CancellationToken cancellationToken = default) where T : class;

    // Ends a pause started by a failure, so an admin can check at once whether Gemini works again.
    void Resume();
}
