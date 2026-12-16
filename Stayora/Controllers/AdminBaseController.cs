using Microsoft.AspNetCore.Mvc;

namespace Stayora.Controllers
{
    public class AdminBaseController : Controller
    {
        protected void Success(string message) => TempData["Success"] = message;
        protected void Error(string message) => TempData["Error"] = message;
        protected void Notify(bool succeeded, string successMessage, string errorMessage) => TempData[succeeded ? "Success" : "Error"] = succeeded ? successMessage : errorMessage;
    }
}
