using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Stayora.Dtos;
using Stayora.Localization;

namespace Stayora.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public abstract class AdminBaseController : Controller
{
    protected const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private IStringLocalizer<SharedResource>? _localizer;

    protected IStringLocalizer<SharedResource> Localizer => _localizer ??= HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();

    protected void Success(string key, params object[] args) => TempData["Success"] = Localizer[key, args].Value;

    protected void Error(string key, params object[] args) => TempData["Error"] = Localizer[key, args].Value;

    protected void Notify(bool succeeded, string successKey, string errorKey, params object[] args)
    {
        if (succeeded) Success(successKey, args);
        else Error(errorKey, args);
    }

    protected void AddViolations(IEnumerable<RuleViolation> violations)
    {
        foreach (var violation in violations) ModelState.AddModelError(violation.Field, Localizer[violation.MessageKey, violation.Args]);
    }

    protected IActionResult RedirectToLocal(string? returnUrl, string fallbackAction) => Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction(fallbackAction);

    protected void NotifyDelete(DeletionResult result, string entity)
    {
        switch (result.Outcome)
        {
            case DeletionOutcome.Deleted: Success($"{entity}.Deleted"); break;
            case DeletionOutcome.InUse: TempData["Error"] = Localizer.Plural($"{entity}.InUse", result.UsageCount).Value; break;
            default: Error($"{entity}.NotFound"); break;
        }
    }
}