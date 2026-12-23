namespace Stayora.Models.Admin;

public record DeleteButtonModel(string Url, string Name, int UsageCount, string? CssClass = null, string HintKey = "Common.InUseHint");