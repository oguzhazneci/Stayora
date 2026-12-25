using Stayora.Dtos.DashboardDtos;
using Stayora.Entities;

namespace Stayora.Tests;

public class PeriodMetricsTests
{
    private static Reservation Stay(string checkIn, string checkOut, ReservationStatus status, decimal total) => new() { CheckInDate = DateTime.Parse(checkIn), CheckOutDate = DateTime.Parse(checkOut), Status = status, TotalPrice = total };

    [Fact]
    public void Calculate_uses_check_out_for_revenue_and_nights_inside_the_period_for_occupancy()
    {
        Reservation[] reservations =
        [
            Stay("2027-02-27", "2027-03-03", ReservationStatus.Completed, 400),
            Stay("2027-03-10", "2027-03-15", ReservationStatus.Confirmed, 500),
            Stay("2027-03-20", "2027-03-22", ReservationStatus.Cancelled, 200),
            Stay("2027-03-28", "2027-04-02", ReservationStatus.Completed, 500)
        ];

        var metrics = PeriodMetrics.Calculate(reservations, new ReportingPeriod(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31)), 2);

        Assert.Equal(400m, metrics.Revenue);
        Assert.Equal(500m, metrics.ExpectedRevenue);
        Assert.Equal(4, metrics.SoldNights);
        Assert.Equal(100m, metrics.AverageDailyRate);
        Assert.Equal(11, metrics.OccupiedNights);
        Assert.Equal(62, metrics.AvailableNights);
        Assert.Equal(11d / 62, metrics.Occupancy);
        Assert.Equal(5d, metrics.AverageStay);
        Assert.Equal(1d / 3, metrics.CancellationRate);
    }

    [Fact]
    public void Calculate_returns_null_ratios_when_there_is_nothing_to_divide()
    {
        var metrics = PeriodMetrics.Calculate([], new ReportingPeriod(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31)), 0);

        Assert.Equal(0m, metrics.Revenue);
        Assert.Null(metrics.AverageDailyRate);
        Assert.Null(metrics.Occupancy);
        Assert.Null(metrics.AverageStay);
        Assert.Null(metrics.CancellationRate);
    }
}
