using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tp1_CommerceElectronique.Data;
using Tp1_CommerceElectronique.Models;
using System.Linq;

namespace Tp1_CommerceElectronique.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BooksController(ApplicationDbContext db)
        {
            _db = db;
        }

        [Authorize]
        public IActionResult Index(string search, string category)
        {
            var books = _db.Books.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                books = books.Where(b => b.Title.Contains(search) || b.Author.Contains(search));

            if (!string.IsNullOrEmpty(category) && category != "All")
                books = books.Where(b => b.Category == category);

            ViewBag.Categories = _db.Books.Select(b => b.Category).Distinct().ToList();
            ViewBag.SelectedCategory = category;
            ViewBag.SearchQuery = search;

            return View(books.ToList());
        }

        [Authorize]
        public IActionResult Details(int id)
        {
            var book = _db.Books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            ViewBag.Title = book.Title;
            return View(book);
        }
    }
}
