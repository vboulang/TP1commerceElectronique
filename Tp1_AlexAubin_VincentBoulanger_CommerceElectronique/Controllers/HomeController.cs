using Microsoft.AspNetCore.Mvc;
using Tp1_CommerceElectronique.Data;

namespace Tp1_CommerceElectronique.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var livres = _db.Books
                            .OrderByDescending(b => b.Id)
                            .Take(3)                       
                            .ToList();

            return View(livres);
        }
        public IActionResult Error(int statusCode)
        {
            ViewBag.Title = "Erreur";
            ViewBag.StatusCode = statusCode;
            return View();
        }
    }
}
