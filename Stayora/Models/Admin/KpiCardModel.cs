namespace Stayora.Models.Admin;

public enum ChangeKind { Relative, Points }

public record KpiCardModel(string LabelKey, string Value, string Icon, string Tone, string? Hint = null, double? Change = null, ChangeKind ChangeKind = ChangeKind.Relative, bool LowerIsBetter = false);

public static class Kpi
{
    public static double? Relative(decimal? current, decimal? previous) => current is null || previous is null or 0m ? null : (double)((current.Value - previous.Value) / previous.Value);

    public static double? Relative(double? current, double? previous) => current is null || previous is null or 0d ? null : (current.Value - previous.Value) / previous.Value;

    public static double? Points(double? current, double? previous) => current is null || previous is null ? null : (current.Value - previous.Value) * 100;
}