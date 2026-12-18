namespace Stayora.Models.Admin;

public record CategoryIcon(string Key, string Label, string Svg);

public static class CategoryIcons
{
    public static readonly IReadOnlyList<CategoryIcon> All =
    [
        new("home",     "Ev",      "<path d='M4 11 12 4.5 20 11'/><path d='M6 9.5v10h12v-10'/><path d='M10 19.5v-5h4v5'/>"),
        new("beach",    "Sahil",   "<path d='M4 12a8 8 0 0 1 16 0z'/><path d='M12 12v6'/><path d='M3 20c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0'/>"),
        new("mountain", "Dağ",     "<path d='M3 19 9.5 8l3.5 6 2.5-4L21 19z'/>"),
        new("city",     "Şehir",   "<path d='M4 20V9h5v11M9 20V4h7v16M16 20v-8h4v8M3 20h18'/>"),
        new("forest",   "Orman",   "<path d='M12 3.5 17 11h-3l4 6H6l4-6H7z'/><path d='M12 17v3.5'/>"),
        new("cabin",    "Kır Evi", "<path d='M3 20 12 4l9 16z'/><path d='M9.5 20l2.5-4.5 2.5 4.5'/>"),
        new("lake",     "Göl",     "<path d='M3 9c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0M3 13.5c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0M3 18c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0'/>"),
        new("luxury",   "Lüks",    "<path d='M12 3.5l2.6 5.3 5.9.9-4.3 4.1 1 5.8L12 16.9l-5.2 2.7 1-5.8-4.3-4.1 5.9-.9z'/>"),
        new("historic", "Tarihi",  "<path d='M3 10.5 12 4.5l9 6z'/><path d='M5.5 10.5V18M10 10.5V18M14 10.5V18M18.5 10.5V18M3.5 20h17'/>")
    ];

    private const string FallbackSvg = "<circle cx='12' cy='12' r='8' stroke-dasharray='2 3'/>";

    public static string GetSvg(string? key) => All.FirstOrDefault(i => i.Key == key)?.Svg ?? FallbackSvg;

    public static bool IsValid(string? key) => All.Any(i => i.Key == key);
}