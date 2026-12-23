namespace Stayora.Models.Admin;

public record ActiveToggleModel(string Id, bool IsActive, string? CssClass = null, string? ReturnUrl = null);