using Stayora.Dtos.ReservationDtos;
using Stayora.Entities;

namespace Stayora.Services;

public record MonthlySummaryRow(DateOnly Month, int CompletedStays, int SoldNights, decimal Revenue, decimal ExpectedRevenue, int Cancelled);

public static class MonthlySummary
{
    // Grouped by check-out month, the same basis as the dashboard revenue figures.
    public static IReadOnlyList<MonthlySummaryRow> Build(IEnumerable<ReservationListItemDto> reservations)
    {
        return reservations.GroupBy(x => new DateOnly(x.CheckOutDate.Year, x.CheckOutDate.Month, 1)).OrderBy(g => g.Key).Select(g =>
        {
            var completed = g.Where(x => x.Status == ReservationStatus.Completed).ToList();
            return new MonthlySummaryRow(g.Key, completed.Count, completed.Sum(x => x.Nights), completed.Sum(x => x.TotalPrice), g.Where(x => x.Status == ReservationStatus.Confirmed).Sum(x => x.TotalPrice), g.Count(x => x.Status == ReservationStatus.Cancelled));
        }).ToList();
    }
}
