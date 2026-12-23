using Stayora.Dtos.ReservationDtos;
using Stayora.Dtos.ReviewDtos;

namespace Stayora.Dtos.DashboardDtos;

public record DashboardSummary(DateOnly Today, ReportingPeriod Period, ReportingPeriod PreviousPeriod, PeriodMetrics Current, PeriodMetrics Previous, decimal ExpectedRevenue, int ConfirmedCount, long ActiveHouseCount, int CustomerCount, int VipCount, RatingSummary Ratings, List<ReservationListItemDto> TodayReservations, int OccupiedTonight, long PendingReservations, long AwaitingCompletion, long PendingReviews, IReadOnlyList<MonthlyMetrics> Months);