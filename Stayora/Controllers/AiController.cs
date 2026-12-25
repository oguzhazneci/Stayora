using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stayora.Dtos;
using Stayora.Models.Admin;
using Stayora.Services;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Controllers;

public class AiController(IAiTextService aiTextService, ITranslationService translationService, IOptions<GeminiSettings> settings) : AdminBaseController
{
    private const string PingInstruction = "You are a connectivity check. Answer only with the requested JSON.";
    private static readonly object PingSchema = new { type = "OBJECT", properties = new { ok = new { type = "BOOLEAN" } }, required = new[] { "ok" } };

    private sealed record PingResult(bool Ok);

    public IActionResult Index()
    {
        return View(new AiStatusViewModel(settings.Value, aiTextService.Health));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Test()
    {
        aiTextService.Resume();
        var started = Stopwatch.GetTimestamp();
        var result = await aiTextService.GenerateJsonAsync<PingResult>(PingInstruction, "Return ok = true.", PingSchema);
        if (result.Succeeded) Success("Ai.TestSucceeded", (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        else Error($"Ai.Failure.{result.Failure}");
        return RedirectToAction(nameof(Index));
    }

    // Called from the admin forms with fetch; the antiforgery token travels in the RequestVerificationToken header.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Translate([FromBody] TranslationRequest? request, CancellationToken cancellationToken)
    {
        var sources = TranslationRules.Normalize(request?.Items);
        if (sources.Count == 0) return BadRequest(new { message = Localizer["Translation.NothingToFill"].Value });

        var result = await translationService.TranslateAsync(sources, cancellationToken);
        return result.Value is { } items ? Ok(new { items }) : StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = Localizer[$"Ai.Failure.{result.Failure}"].Value });
    }
}