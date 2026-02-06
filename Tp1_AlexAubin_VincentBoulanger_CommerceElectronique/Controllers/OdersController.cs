using Microsoft.AspNetCore.Mvc;

namespace Tp1_CommerceElectronique.Controllers
{
    public class OrdersController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Commandes";
            return View();
        }
    }
}
