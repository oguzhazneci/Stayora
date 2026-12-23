using Stayora.Entities;
using Stayora.Services;

namespace Stayora.Dtos.DashboardDtos;

public record PeriodMetrics(decimal Revenue, decimal ExpectedRevenue, int SoldNights, decimal? AverageDailyRate, int OccupiedNights, long AvailableNights, double? Occupancy, double? AverageStay, double? CancellationRate)
{
    public static PeriodMetrics Calculate(IReadOnlyCollection<Reservation> reservations, ReportingPeriod period, long activeHouseCount)
    {
        var completed = reservations.Where(x => x.Status == ReservationStatus.Completed && period.Contains(x.CheckOutDate)).ToList();
        var revenue = completed.Sum(x => x.TotalPrice);
        var expectedRevenue = reservations.Where(x => x.Status == ReservationStatus.Confirmed && period.Contains(x.CheckOutDate)).Sum(x => x.TotalPrice);
        var soldNights = completed.Sum(Nights);

        var occupiedNights = reservations.Where(x => x.Status is ReservationStatus.Confirmed or ReservationStatus.Completed).Sum(x => ReservationRules.NightsWithin(DateOnly.FromDateTime(x.CheckInDate), DateOnly.FromDateTime(x.CheckOutDate), period.First, period.Last));
        var availableNights = activeHouseCount * period.Days;

        var arrivals = reservations.Where(x => period.Contains(x.CheckInDate)).ToList();
        var stays = arrivals.Where(x => x.Status != ReservationStatus.Cancelled).ToList();

        return new PeriodMetrics(revenue, expectedRevenue, soldNights, soldNights == 0 ? null : Math.Round(revenue / soldNights, 2), occupiedNights, availableNights, availableNights == 0 ? null : (double)occupiedNights / availableNights, stays.Count == 0 ? null : stays.Average(Nights), arrivals.Count == 0 ? null : (double)(arrivals.Count - stays.Count) / arrivals.Count);
    }

    private static int Nights(Reservation reservation) => (reservation.CheckOutDate.Date - reservation.CheckInDate.Date).Days;
}