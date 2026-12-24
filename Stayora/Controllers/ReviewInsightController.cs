using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.ReviewDtos;
using Stayora.Services;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class ReviewInsightController(IReviewInsightService insightService) : AdminBaseController
{
    public async Task<IActionResult> Index()
    {
        return View(await insightService.GetOverviewAsync());
    }

    public async Task<IActionResult> Detail(string id)
    {
        var detail = await insightService.GetDetailAsync(id);
        return detail is null ? NotFound() : View(detail);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Analyze(string id, string? returnUrl)
    {
        var result = await insightService.AnalyzeAsync(id, HttpContext.RequestAborted);
        if (result.Outcome == AnalysisOutcome.Analyzed) Success("ReviewInsight.Analyzed");
        else Error(result.Outcome == AnalysisOutcome.Failed ? $"Ai.Failure.{result.Failure}" : $"ReviewInsight.{result.Outcome}");
        return RedirectToLocal(returnUrl, nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AnalyzePending()
    {
        var result = await insightService.AnalyzePendingAsync(ReviewInsightRules.MaxHousesPerBatch, HttpContext.RequestAborted);
        if (result.Analyzed > 0 || result.StoppedBy is null) Success("ReviewInsight.BulkAnalyzed", result.Analyzed, result.Remaining);
        if (result.StoppedBy is { } failure) Error($"Ai.Failure.{failure}");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        Notify(await insightService.DeleteAsync(id), "ReviewInsight.Deleted", "ReviewInsight.NotFound");
        return RedirectToAction(nameof(Index));
    }
}