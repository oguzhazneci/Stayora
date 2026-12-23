namespace Stayora.Dtos.DashboardDtos;

public record ReportingPeriod(DateOnly First, DateOnly Last)
{
    public int Days => Last.DayNumber - First.DayNumber + 1;

    public bool Contains(DateOnly date) => date >= First && date <= Last;

    public bool Contains(DateTime date) => Contains(DateOnly.FromDateTime(date));
}