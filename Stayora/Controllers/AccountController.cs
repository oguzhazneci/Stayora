using Microsoft.Extensions.Localization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;
using Microsoft.AspNetCore.RateLimiting;

namespace Stayora.Controllers;

public class AccountController(IAdminService adminService, IStringLocalizer<SharedResource> localizer, ILogger<AccountController> logger) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToLocal(returnUrl);
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var admin = await adminService.ValidateCredentialsAsync(model.UserName, model.Password);
        if (admin is null)
        {
            logger.LogWarning("Failed admin login attempt.");
            ModelState.AddModelError(string.Empty, localizer["Account.InvalidCredentials"]);
            return View(model);
        }

        Claim[] claims = [new(ClaimTypes.NameIdentifier, admin.AdminId), new(ClaimTypes.Name, admin.UserName), new(AdminClaimTypes.FullName, admin.FullName)];
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = localizer["Account.LoggedOut"].Value;
        return RedirectToAction(nameof(Login));
    }

    private IActionResult RedirectToLocal(string? returnUrl) => Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Dashboard");
}