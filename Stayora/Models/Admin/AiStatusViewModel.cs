using Stayora.Dtos;
using Stayora.Settings;

namespace Stayora.Models.Admin;

public record AiStatusViewModel(GeminiSettings Settings, AiHealth Health)
{
    public bool IsReady => Settings.IsConfigured;
    public string StatusKey => !Settings.Enabled ? "Ai.StatusDisabled" : !Settings.HasApiKey ? "Ai.StatusNoKey" : Health.PausedUntil is not null ? "Ai.StatusPaused" : "Ai.StatusReady";
    public string StatusClass => !IsReady ? "st-badge-passive" : Health.PausedUntil is not null ? "st-badge-warning" : "st-badge-active";
}
