namespace Stayora.Models.Admin;

public record ChartSeries(string Name, IReadOnlyList<double> Values, string ColorVar);

public record ChartData(string Type, IReadOnlyList<string> Labels, IReadOnlyList<string> TooltipTitles, IReadOnlyList<ChartSeries> Series, string Format, int? ForecastFrom = null, string? TotalLabel = null);