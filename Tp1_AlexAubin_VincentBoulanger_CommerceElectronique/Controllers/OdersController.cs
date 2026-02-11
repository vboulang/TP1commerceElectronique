using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Tp1_CommerceElectronique.Data;
using Tp1_CommerceElectronique.Models;

namespace Tp1_CommerceElectronique.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _db;

        public OrdersController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Checkout()
        {
            // Récupérer le panier depuis la session
            var cartJson = HttpContext.Session.GetString("Cart");
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson);

            return View(cart);
        }

        [HttpPost]
        public IActionResult PlaceOrder()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson);

            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Index", "Books");
            }

            var order = new Order
            {
                Username = User.Identity.Name,
                OrderDate = DateTime.Now,
                Total = cart.Sum(i => i.Price * i.Quantity)
            };

            _db.Orders.Add(order);
            _db.SaveChanges();

            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductTitle = item.Title,
                    Price = item.Price,
                    Quantity = item.Quantity
                };
                _db.OrderItems.Add(orderItem);
            }

            _db.SaveChanges();

            HttpContext.Session.Remove("Cart");

            TempData["Success"] = "Votre commande a été passée avec succès !";
            return RedirectToAction("Index", "Books");
        }

        public IActionResult History()
        {
            var username = User.Identity.Name;
            var orders = _db.Orders
                            .Where(o => o.Username == username)
                            .OrderByDescending(o => o.OrderDate)
                            .ToList();

            return View(orders);
        }
        [HttpGet]
        public IActionResult CreateCheckoutSession()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson);

            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Checkout");
            }

            var options = new Stripe.Checkout.SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = cart.Select(i => new Stripe.Checkout.SessionLineItemOptions
                {
                    PriceData = new Stripe.Checkout.SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(i.Price * 100),
                        Currency = "eur",
                        ProductData = new Stripe.Checkout.SessionLineItemPriceDataProductDataOptions
                        {
                            Name = i.Title
                        }
                    },
                    Quantity = i.Quantity
                }).ToList(),
                Mode = "payment",
                SuccessUrl = Url.Action("PaymentSuccess", "Orders", null, Request.Scheme),
                CancelUrl = Url.Action("Checkout", "Orders", null, Request.Scheme)
            };

            var service = new Stripe.Checkout.SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }

        public IActionResult PaymentSuccess()
        {
            HttpContext.Session.Remove("Cart");
            ViewBag.Message = "Paiement réussi ! Merci pour votre commande.";
            return View();
        }

    }
}
