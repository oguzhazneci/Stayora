using System.Diagnostics;
using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Stayora.Models;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class HomeController(IStayCatalogService catalogService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await catalogService.GetHomeAsync());
    }

    [HttpGet("privacy")]
    public IActionResult Privacy()
    {
        return View();
    }

    // No HTTP method attribute: re-executed requests keep their original method, so a failed POST must reach this page too.
    [Route("error/{code:int?}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? code)
    {
        var status = code is >= 400 and <= 599 ? code.Value : StatusCodes.Status500InternalServerError;
        Response.StatusCode = status;
        return View(new ErrorViewModel { StatusCode = status, RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet("sitemap.xml")]
    public async Task<IActionResult> Sitemap()
    {
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var stayUrls = (await catalogService.GetActiveStayIdsAsync()).Select(id => Url.Action("Detail", "Stay", new { id }, Request.Scheme));
        var urls = new[] { Url.Action(nameof(Index), "Home", null, Request.Scheme), Url.Action("Index", "Stay", null, Request.Scheme), Url.Action(nameof(Privacy), "Home", null, Request.Scheme) }.Concat(stayUrls);
        var document = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(ns + "urlset", urls.Select(url => new XElement(ns + "url", new XElement(ns + "loc", url)))));
        return Content($"{document.Declaration}\n{document}", "application/xml", Encoding.UTF8);
    }

    [HttpGet("robots.txt")]
    public IActionResult Robots()
    {
        string[] lines = ["User-agent: *", "Disallow: /Account/", "Disallow: /booking/", "Disallow: /favorites", "Disallow: /stays/*/book", $"Sitemap: {Url.Action(nameof(Sitemap), "Home", null, Request.Scheme)}"];
        return Content(string.Join('\n', lines) + "\n", "text/plain", Encoding.UTF8);
    }
}
