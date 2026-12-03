using Microsoft.AspNetCore.Mvc;
using Stayora.Services.Abstract;

namespace Stayora.ViewComponents;

public class ReviewStatisticsViewComponent : ViewComponent
{
    private readonly IReviewService _reviewService;

    public ReviewStatisticsViewComponent(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var statistics = await _reviewService.GetStatisticsAsync();
        return View(statistics);
    }
}