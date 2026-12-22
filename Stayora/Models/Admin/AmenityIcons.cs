namespace Stayora.Models.Admin;

public static class AmenityIcons
{
    public static readonly IReadOnlyList<IconOption> All =
    [
        new("wifi", "<path d='M2.5 9a14 14 0 0 1 19 0'/><path d='M5.5 12.5a9.5 9.5 0 0 1 13 0'/><path d='M8.5 16a5 5 0 0 1 7 0'/><circle cx='12' cy='19' r='1'/>"),
        new("ac", "<path d='M12 3v18M4.2 7.5l15.6 9M4.2 16.5l15.6-9'/><path d='M9.5 4.5 12 6l2.5-1.5M9.5 19.5 12 18l2.5 1.5'/>"),
        new("kitchen", "<path d='M4 10h16v6.5a3 3 0 0 1-3 3H7a3 3 0 0 1-3-3z'/><path d='M2.5 10h19M9 6.5c0-1 .5-2 1.5-2M13 6.5c0-1 .5-2 1.5-2'/>"),
        new("washer", "<rect x='4.5' y='3.5' width='15' height='17' rx='2'/><circle cx='12' cy='13' r='4'/><path d='M7.5 7h2'/>"),
        new("workspace", "<rect x='5' y='5' width='14' height='10' rx='1.5'/><path d='M3 19h18'/>"),
        new("tv", "<rect x='3.5' y='5' width='17' height='11.5' rx='1.5'/><path d='M8.5 20h7M12 16.5V20'/>"),
        new("balcony", "<path d='M7 12V5.5h10V12'/><path d='M4 12h16M5.5 12v7M9.5 12v7M14.5 12v7M18.5 12v7M4 19h16'/>"),
        new("elevator", "<rect x='5' y='3.5' width='14' height='17' rx='1.5'/><path d='m9.5 9.5 2.5-2.5 2.5 2.5M9.5 14.5l2.5 2.5 2.5-2.5'/>"),
        new("parking", "<rect x='4' y='4' width='16' height='16' rx='3'/><path d='M10 16.5v-9h3a2.5 2.5 0 0 1 0 5h-3'/>"),
        new("heating", "<path d='M12 3.5c3 3.5 5.5 6.2 5.5 10a5.5 5.5 0 0 1-11 0c0-2.3 1.2-4 2.7-5.5.3 1.8 1.2 2.9 2.3 3.3-.5-2.8.2-5.3.5-7.8z'/>"),
        new("coffee", "<path d='M5 9h11v5a5 5 0 0 1-5 5h-1a5 5 0 0 1-5-5z'/><path d='M16 10.5h1.5a2.5 2.5 0 0 1 0 5H16M8.5 3.5V6M12 3.5V6'/>"),
        new("pets", "<circle cx='7.5' cy='9' r='1.8'/><circle cx='11' cy='6' r='1.8'/><circle cx='15' cy='6.5' r='1.8'/><circle cx='17.5' cy='10.5' r='1.8'/><path d='M12 12.5c-2.5 0-5 3-5 5a2.2 2.2 0 0 0 3 2c.8-.3 1.3-.5 2-.5s1.2.2 2 .5a2.2 2.2 0 0 0 3-2c0-2-2.5-5-5-5z'/>")
    ];

    private const string FallbackSvg = "<circle cx='12' cy='12' r='8' stroke-dasharray='2 3'/>";

    public static string GetSvg(string? key) => All.FirstOrDefault(i => i.Key == key)?.Svg ?? FallbackSvg;

    public static bool IsValid(string? key) => All.Any(i => i.Key == key);
}