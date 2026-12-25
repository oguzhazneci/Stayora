using QuestPDF.Drawing;
using QuestPDF.Infrastructure;

namespace Stayora.Infrastructure;

public static class PdfSetup
{
    public const string BodyFont = "Titillium Web";
    public const string DisplayFont = "Bodoni Moda";

    // Fonts are embedded in the assembly so the PDF looks the same on any server, with or without installed fonts.
    public static void Configure()
    {
        // Fully qualified: Stayora.Settings is a namespace and would win over a using directive.
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.FontDiscoveryPath = null;
        // A guest name in a script our fonts do not cover should print as empty boxes, not fail the whole document.
        QuestPDF.Settings.ThrowOnMissingTextGlyphs = false;

        var assembly = typeof(PdfSetup).Assembly;
        foreach (var file in new[] { "TitilliumWeb-Regular.ttf", "TitilliumWeb-Bold.ttf", "BodoniModa-Variable.ttf" }) FontManager.RegisterFontFromEmbeddedResource(assembly, $"Fonts.{file}");
    }
}
