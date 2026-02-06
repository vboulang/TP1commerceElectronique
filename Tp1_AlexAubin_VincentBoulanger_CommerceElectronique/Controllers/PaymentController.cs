using Microsoft.AspNetCore.Mvc;

namespace Tp1_CommerceElectronique.Controllers
{
    public class PaymentController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Paiement";
            return View();
        }
    }
}
