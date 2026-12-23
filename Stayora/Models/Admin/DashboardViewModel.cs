using System.Globalization;
using Stayora.Dtos.DashboardDtos;

namespace Stayora.Models.Admin;

public record DashboardViewModel(string GreetingKey, string DateText, DashboardSummary Summary)
{
    public IReadOnlyList<CalendarMovement> TodayMovements { get; } = CalendarMovement.From(Summary.TodayReservations, Summary.Today, Summary.Today).ToList();

    // The year is only shown where it changes, so twelve labels stay short.
    public IReadOnlyList<string> MonthLabels { get; } = Summary.Months.Select((m, i) => m.Month.ToString(i == 0 || m.Month.Month == 1 ? "MMM yyyy" : "MMM", CultureInfo.CurrentCulture)).ToList();

    public IReadOnlyList<string> MonthTitles { get; } = Summary.Months.Select(m => m.Month.ToString("Y", CultureInfo.CurrentCulture)).ToList();

    public int CurrentMonthIndex { get; } = Summary.Months.ToList().FindIndex(m => m.Month == Summary.Period.First);
}