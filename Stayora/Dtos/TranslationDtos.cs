namespace Stayora.Dtos;

public record TranslationRequest(List<TranslationRequestItem>? Items);

public record TranslationRequestItem(string? Key, string? Text, int? MaxLength);

public record TranslatedText(string Key, string En, string It);
