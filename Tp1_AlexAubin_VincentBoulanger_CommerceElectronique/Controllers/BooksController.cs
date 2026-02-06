using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tp1_CommerceElectronique.Models;

namespace Tp1_CommerceElectronique.Controllers
{
    public class BooksController : Controller
    {
        private static List<Book> Books = new List<Book>
        {
            new Book { Id = 1, Title = "Le Petit Prince", Author="Antoine de Saint-Exupéry", Price=12.99m, Description="Un classique de la littérature.", Image="/img/petitprince.jpg", Category="Roman" },
            new Book { Id = 2, Title = "1984", Author="George Orwell", Price=15.50m, Description="Dystopie célèbre.", Image="/img/1984.jpg", Category="Roman" },
            new Book { Id = 3, Title = "Le Comte de Monte-Cristo", Author="Alexandre Dumas", Price=20.00m, Description="Aventure et vengeance.", Image="/img/montecristo.jpg", Category="Roman" }

        };

        public IActionResult Index()
        {
            ViewBag.Title = "Livres";
            return View(Books);
        }

        [Authorize]
        public IActionResult Details(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            ViewBag.Title = book.Title;
            return View(book);
        }
    }
}
