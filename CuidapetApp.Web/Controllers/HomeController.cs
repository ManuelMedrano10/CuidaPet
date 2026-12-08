using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CuidapetApp.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Tutores");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
