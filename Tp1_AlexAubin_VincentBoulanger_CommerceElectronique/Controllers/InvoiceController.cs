using Microsoft.AspNetCore.Mvc;

namespace Tp1_CommerceElectronique.Controllers
{
    public class InvoiceController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Factures";
            return View();
        }
    }
}
