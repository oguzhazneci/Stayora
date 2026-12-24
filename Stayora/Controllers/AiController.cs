using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Controllers;

public class AiController(IAiTextService aiTextService, IOptions<GeminiSettings> settings) : AdminBaseController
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
}