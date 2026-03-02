using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tp1_CommerceElectronique.Data;
using Tp1_CommerceElectronique.Models;

namespace Tp1_CommerceElectronique.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Title = "Inscription";
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user, string ConfirmPassword)
        {
			if (user.Password != ConfirmPassword)
			{
				ViewBag.Error = "Les mots de passe ne correspondent pas";
				return View(user);
			}

			_db.Users.Add(user);
            _db.SaveChanges();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.Title = "Connexion";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string Username, string Password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == Username && u.Password == Password);
            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync("MyCookieAuth", claimsPrincipal);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Nom d'utilisateur ou mot de passe incorrect";
            return View();
        }

        [Authorize]
        public IActionResult Profile()
        {
            var username = User.Identity?.Name;
            if (username == null)
                return RedirectToAction("Login");

            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return NotFound();

            // Total dépensé pour un client
            decimal totalDepense = 0m;
            if (user.Role == "Client")
            {
                totalDepense = _db.Orders
                                   .Where(o => o.UserId == user.Id && o.Status == "Payé")
                                   .Sum(o => (decimal?)o.Total) ?? 0m;
            }

            // Total gains pour un vendeur
            decimal totalGains = 0m;
            if (user.Role == "Vendor")
            {
                var livresDuVendeur = _db.Books
                                         .Where(b => b.VendorId == user.Id)
                                         .Select(b => b.Id)
                                         .ToList();

                totalGains = (from oi in _db.OrderItems
                              join o in _db.Orders on oi.OrderId equals o.Id
                              where livresDuVendeur.Contains(oi.ProductId) && o.Status == "Payé"
                              select oi.Price * oi.Quantity)
                             .Sum();
            }

            ViewBag.TotalDepense = totalDepense;
            ViewBag.TotalGains = totalGains;
            ViewBag.Title = "Profil";

            return View(user);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount()
        {
            var username = User.Identity?.Name;
            if (username == null) return RedirectToAction("Login");

            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return NotFound();

            var orders = _db.Orders.Where(o => o.UserId == user.Id).ToList();
            foreach (var order in orders)
            {
                var orderItems = _db.OrderItems.Where(oi => oi.OrderId == order.Id).ToList();
                _db.OrderItems.RemoveRange(orderItems);
            }

            _db.Orders.RemoveRange(orders);

            _db.Users.Remove(user);

            _db.SaveChanges();

            await HttpContext.SignOutAsync("MyCookieAuth");

            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Index", "Home");
        }
    }
}
