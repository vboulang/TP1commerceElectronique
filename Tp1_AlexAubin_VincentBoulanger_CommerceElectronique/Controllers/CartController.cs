using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Tp1_CommerceElectronique.Models;
using Tp1_CommerceElectronique.Data;

namespace Tp1_CommerceElectronique.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const string SessionKey = "Cart";

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson)!;
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(SessionKey, cartJson);
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.Title = "Panier";
            return View(cart);
        }

        public IActionResult Add(int id)
        {
            var book = _db.Books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.BookId == id);
            if (existing != null)
                existing.Quantity++;
            else
                cart.Add(new CartItem
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Price = book.Price,
                    Quantity = 1
                });

            SaveCart(cart);

            return Redirect("/Books/Index");
        }


        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.BookId == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            SaveCart(cart);
            return RedirectToAction("Index", "Cart");
        }
    }
}
