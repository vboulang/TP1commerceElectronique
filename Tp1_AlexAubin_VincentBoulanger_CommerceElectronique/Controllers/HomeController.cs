using Microsoft.AspNetCore.Mvc;

namespace Tp1_CommerceElectronique.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Accueil";
            return View();
        }
        public IActionResult Error(int statusCode)
        {
            ViewBag.Title = "Erreur";
            ViewBag.StatusCode = statusCode;
            return View();
        }
    }
}
