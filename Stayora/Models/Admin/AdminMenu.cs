namespace Stayora.Models.Admin;

public record AdminMenuItem(string Label, string Controller, string Action, string IconSvg, bool IsActive);

public record AdminMenuGroup(string Label, IReadOnlyList<AdminMenuItem> Items);