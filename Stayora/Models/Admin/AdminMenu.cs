namespace Stayora.Models.Admin;

public record AdminMenuItem(string LabelKey, string Controller, string Action, string IconSvg, bool IsActive);

public record AdminMenuGroup(string LabelKey, IReadOnlyList<AdminMenuItem> Items);