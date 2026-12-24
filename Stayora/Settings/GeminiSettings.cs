using System.ComponentModel.DataAnnotations;

namespace Stayora.Settings;

public class GeminiSettings
{
    public const string SectionName = "Gemini";

    public bool Enabled { get; set; } = true;

    // Never set in appsettings.json: User Secrets in development, the Gemini__ApiKey environment variable in production.
    public string? ApiKey { get; set; }

    [Required]
    public string Model { get; set; } = "gemini-3.5-flash-lite";

    // Visitors wait for this one (the stay assistant), so it stays short.
    [Range(1, 60)]
    public int TimeoutSeconds { get; set; } = 10;

    // Review analysis is started by an admin and sends more text.
    [Range(1, 120)]
    public int AnalysisTimeoutSeconds { get; set; } = 45;

    // After a timeout, quota error or outage, calls are skipped for this long; 0 turns the pause off.
    [Range(0, 600)]
    public int PauseSeconds { get; set; } = 30;

    public bool HasApiKey => !string.IsNullOrWhiteSpace(ApiKey);
    public bool IsConfigured => Enabled && HasApiKey;
}
