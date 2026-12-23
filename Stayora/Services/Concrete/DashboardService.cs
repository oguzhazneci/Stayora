using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Dtos.CustomerDtos;
using Stayora.Dtos.DashboardDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class DashboardService : IDashboardService
{
    public const int ChartMonthsBack = 8;
    public const int ChartMonthsAhead = 3;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly ICustomerService _customerService;
    private readonly IReviewService _reviewService;
    private readonly IReservationService _reservationService;

    public DashboardService(IMongoDatabase database, IOptions<MongoDbSettings> settings, ICustomerService customerService, IReviewService reviewService, IReservationService reservationService)
    {
        _reservationCollection = database.GetCollection<Reservation>(settings.Value.ReservationCollectionName);
        _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
        _customerService = customerService;
        _reviewService = reviewService;
        _reservationService = reservationService;
    }

    public async Task<DashboardSummary> GetSummaryAsync(DateOnly today)
    {
        var current = new ReportingPeriod(new DateOnly(today.Year, today.Month, 1), today);
        var previousFirst = current.First.AddMonths(-1);
        // Compare like with like: the same number of days at the start of the previous month.
        var previous = new ReportingPeriod(previousFirst, previousFirst.AddDays(Math.Min(today.Day, DateTime.DaysInMonth(previousFirst.Year, previousFirst.Month)) - 1));

        var months = Enumerable.Range(-ChartMonthsBack, ChartMonthsBack + ChartMonthsAhead + 1).Select(offset => current.First.AddMonths(offset)).Select(first => new ReportingPeriod(first, first.AddMonths(1).AddDays(-1))).ToList();
        var reservationsTask = LoadReservationsAsync(months[0].First, months[^1].Last); var confirmedTask = _reservationCollection.Find(x => x.Status == ReservationStatus.Confirmed).Project(x => x.TotalPrice).ToListAsync();
        var pendingTask = _reservationCollection.CountDocumentsAsync(x => x.Status == ReservationStatus.Pending);
        var activeHousesTask = _houseCollection.CountDocumentsAsync(x => x.IsActive);
        var customersTask = _customerService.GetCustomerListAsync(new CustomerListQuery());
        var reviewsTask = _reviewService.GetStatisticsAsync();
        var todayTask = _reservationService.GetMovementsAsync(today, today);
        var awaitingTask = _reservationService.CountAwaitingCompletionAsync();
        await Task.WhenAll(reservationsTask, confirmedTask, pendingTask, activeHousesTask, customersTask, reviewsTask, todayTask, awaitingTask);

        var reservations = reservationsTask.Result;
        var activeHouses = activeHousesTask.Result;
        var customers = customersTask.Result;
        var reviews = reviewsTask.Result;
        var occupiedTonight = reservations.Count(x => x.Status is ReservationStatus.Confirmed or ReservationStatus.Completed && ReservationRules.NightsWithin(DateOnly.FromDateTime(x.CheckInDate), DateOnly.FromDateTime(x.CheckOutDate), today, today) == 1);

        return new DashboardSummary(today, current, previous, PeriodMetrics.Calculate(reservations, current, activeHouses), PeriodMetrics.Calculate(reservations, previous, activeHouses), confirmedTask.Result.Sum(), confirmedTask.Result.Count, activeHouses, customers.Customers.Count, customers.SegmentCounts.GetValueOrDefault(CustomerSegment.Vip), reviews.Published, todayTask.Result, occupiedTonight, pendingTask.Result, awaitingTask.Result, reviews.PendingCount, months.Select(month => new MonthlyMetrics(month.First, PeriodMetrics.Calculate(reservations, month, activeHouses))).ToList());
    }

    // Everything that touches either period: stays overlapping it, arrivals in it and check-outs in it.
    private async Task<List<Reservation>> LoadReservationsAsync(DateOnly first, DateOnly last)
    {
        var start = first.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = last.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        return await _reservationCollection.Find(x => x.CheckInDate <= end && x.CheckOutDate >= start).ToListAsync();
    }
}