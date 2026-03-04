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

        [HttpGet]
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
        public IActionResult Details(int id)
        {
            var order = _db.Orders.Find(id);
            if (order == null || order.Username != User.Identity.Name)
            {
                return NotFound();
            }
            var items = _db.OrderItems
                .Where(oi => oi.OrderId == id)
                .ToList();
            ViewBag.Items = items;
            return View(order);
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

            // Récupérer l'utilisateur connecté
            var username = User.Identity.Name;
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                TempData["Error"] = "Utilisateur introuvable.";
                return RedirectToAction("Checkout");
            }

            // Créer la commande
            var order = new Order
            {
                UserId = user.Id,           
                Username = username,
                OrderDate = DateTime.Now,
                Total = cart.Sum(i => i.Price * i.Quantity),
                Status = "En cours"
            };

            _db.Orders.Add(order);
            _db.SaveChanges();

            // Créer les items de commande
            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductTitle = item.Title,
                    ProductId = item.BookId,
                    Price = item.Price,
                    Quantity = item.Quantity,
                };
                _db.OrderItems.Add(orderItem);
            }

            _db.SaveChanges();

            // Créer la session Stripe
            var options = new Stripe.Checkout.SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                BillingAddressCollection = "required",
                LineItems = cart.Select(i => new Stripe.Checkout.SessionLineItemOptions
                {
                    PriceData = new Stripe.Checkout.SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(i.Price * 100),
                        Currency = "cad",
                        ProductData = new Stripe.Checkout.SessionLineItemPriceDataProductDataOptions
                        {
                            Name = i.Title
                        }
                    },
                    Quantity = i.Quantity
                }).ToList(),
                Mode = "payment",
                SuccessUrl = Url.Action("PaymentSuccess", "Orders", new { orderId = order.Id }, Request.Scheme),
                CancelUrl = Url.Action("Checkout", "Orders", null, Request.Scheme)
            };

            var service = new Stripe.Checkout.SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }

        public IActionResult PaymentSuccess(int orderId)
        {
            var order = _db.Orders.Find(orderId);

            if (order == null)
            {
                ViewBag.Message = "Commande introuvable.";
            }
            else
            {
                order.Status = "Payé";
                _db.SaveChanges();
			    HttpContext.Session.Remove("Cart");
                ViewBag.Message = "Paiement réussi ! Merci pour votre commande.";

            }
            return View();
        }

    }
}
