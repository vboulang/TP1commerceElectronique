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
        [Authorize(Roles = "Vendor")]
        public IActionResult Vendor()
        {
            return View();
        }
        [HttpPost]
        [Authorize (Roles = "Vendor")]

		public async Task<IActionResult> AjoutLivre(Book livre, IFormFile fichierImage)
        {
			var username = User.Identity?.Name;
			var userConnected = _db.Users.FirstOrDefault(u => u.Username == username);

			if (userConnected == null)
			{
				return RedirectToAction("Login", "Account");
			}
			ModelState.Remove("Image"); // On ignore la validation de l'image, car elle est facultative
            ModelState.Remove("Price"); // On ignore la validation du prix, car on le valide manuellement et on le formate correctement
			if (ModelState.IsValid)
            {
                if (fichierImage != null && fichierImage.Length > 0)
                {
                    string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);
                    //Ajouter un bout au nom pour éviter les doublons
                    string fileName = Guid.NewGuid().ToString() + "_" + fichierImage.FileName;
                    string filePath = Path.Combine(folder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await fichierImage.CopyToAsync(stream);
				    }
                    //on ne veut pas le path complet, seulement le relatif par rapport a wwwroot
                    livre.Image = "/img/" + fileName;
                    livre.VendorId = userConnected.Id;
                }
				
				_db.Books.Add(livre);
                await _db.SaveChangesAsync();
				TempData["SuccessMessage"] = "Le livre a été ajouté avec succès à la boutique !";
                //return RedirectToAction("Vendor");
				return View("Vendor", livre);
			}
			var listErreurs = string.Join(" | ", ModelState.Values
								.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
			TempData["ErrorMessage"] = "Une erreur est survenue lors de l'ajout du livre. Veuillez vérifier les informations et réessayer." + listErreurs;
            return View("Vendor", livre);
		}
    }
}
