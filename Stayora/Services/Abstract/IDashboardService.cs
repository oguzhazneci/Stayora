using Stayora.Dtos.DashboardDtos;

namespace Stayora.Services.Abstract;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(DateOnly today);
}