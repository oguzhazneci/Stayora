namespace Stayora.Models.Site;

// With Text the button shows its name; without it the name comes from Label (icon-only button on cards).
public record FavoriteButtonModel(string HouseId, string Label, string? Text = null);
