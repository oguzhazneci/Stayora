using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Stayora.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AdminBaseController : Controller
    {
        protected void Success(string message) => TempData["Success"] = message;
        protected void Error(string message) => TempData["Error"] = message;
        protected void Notify(bool succeeded, string successMessage, string errorMessage) => TempData[succeeded ? "Success" : "Error"] = succeeded ? successMessage : errorMessage;
    }
}
