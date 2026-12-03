using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Common
{
    public abstract class AppControllerBase : Controller
    {
        protected void ShowSuccess(string message) => TempData["Success"] = message;
        protected void ShowError(string message) => TempData["Error"] = message;
        
        protected void AddServiceErrors(IReadOnlyDictionary<string, string> errores, string? error)
        {
            foreach (var (campo, mensaje) in errores)
            {
                ModelState.AddModelError(campo, mensaje);
            }

            if (errores.Count == 0 && !string.IsNullOrWhiteSpace(error))
            {
                ModelState.AddModelError(string.Empty, error);
            }
        }

        protected IActionResult RedirectToLocal(string? returnUrl, string fallbackAction, string? fallbackController = null)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(fallbackAction, fallbackController);
        }
    }
}
