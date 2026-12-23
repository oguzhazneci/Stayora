namespace Stayora.Models.Admin;

public record FeaturedToggleModel(string Id, bool IsFeatured, int? DisplayOrder, string? CssClass = null, string? ReturnUrl = null);