using Newtonsoft.Json;
using Stripe;
using System.Diagnostics.SymbolStore;
using System.Globalization;
using Tp1_CommerceElectronique.Data;
using Tp1_CommerceElectronique.Models;

namespace Tp1_AlexAubin_VincentBoulanger_CommerceElectronique.Data
{
	public class DbInitializer
	{

		private static readonly string[] _fakeAuthors =
		{
			"Java Script", "Marc Dotnet", "Ruby Rail", "Ray Act", "Sharp See", "Apple Swift", "Aang Ulard", "Seeplu Splus"
		};
		// Génère un auteur aléatoire à partir de la liste. Si dans la boucle, ce n'est plus aléatoire...
		private static readonly Random _rand = new Random();

		// Ajoute un vendeur pour l'ajout de produit
		public static async Task FetchUsers(ApplicationDbContext context)
		{
			//On vérifie que la BD existe
			context.Database.EnsureCreated();

			if (context.Users.Any())
			{
				return;
			}
			var vendorList = new List<User>
			{
				new User { Username = "JeanVend", Email = "JeanVendPlein@commerce.com", Password = "Vendre", Role = "Vendor" },
				new User { Username = "AliceVend", Email = "AliceVendPlein@commerce2.com", Password = "Vendre", Role = "Vendor" },
			};
			context.Users.AddRange(vendorList);
			context.SaveChanges();
		}
		public static async Task FetchBooks(ApplicationDbContext context)
		{
			//On vérifie que la BD existe
			context.Database.EnsureCreated();

			if (context.Books.Any())
			{
				return;
			}
			var vendor = context.Users.FirstOrDefault(u => u.Username == "JeanVend");
			//Ajout des livres manuels
			var livreAjoutManuel = new List<Book>
			{
				new Book { Title = "Le Petit Prince", Author = "Antoine de Saint-Exupéry", Price = 12.99m, Description = "Un classique de la littérature.", Image = "/img/petitprince.jpg", Category = "Roman", VendorId = vendor.Id },
				new Book { Title = "1984", Author = "George Orwell", Price = 15.50m, Description = "Dystopie célèbre.", Image = "/img/1984.jpg", Category = "Roman", VendorId = vendor.Id },
				new Book { Title = "Le Comte de Monte-Cristo", Author = "Alexandre Dumas", Price = 20.00m, Description = "Aventure et vengeance.", Image = "/img/montecristo.jpg", Category = "Aventure", VendorId = vendor.Id },
				new Book { Title = "Harry Potter à l'école des sorciers", Author = "J.K. Rowling", Price = 18.99m, Description = "Magie et aventures.", Image = "/img/harrypotter1.jpg", Category = "Fantastique", VendorId = vendor.Id },
				new Book { Title = "Sapiens", Author = "Yuval Noah Harari", Price = 22.00m, Description = "Histoire de l'humanité.", Image = "/img/sapiens.jpg", Category = "Documentaire", VendorId = vendor.Id },
				new Book { Title = "Le Seigneur des Anneaux", Author = "J.R.R. Tolkien", Price = 30.00m, Description = "Épopée fantastique.", Image = "/img/seigneurdesanneaux.jpg", Category = "Fantastique", VendorId = vendor.Id }

			};
			context.Books.AddRange(livreAjoutManuel);
			await context.SaveChangesAsync();

			//Ajout des livres de l'api ItBook
			using var httpClient = new HttpClient();
			try
			{
				using var response = await httpClient.GetAsync("https://api.itbook.store/1.0/new");
				if (response.IsSuccessStatusCode)
				{
					var content = await response.Content.ReadAsStringAsync();
					var data = JsonConvert.DeserializeObject<ItBookResponse>(content);
					if (data.Error != "0")
					{
						throw new Exception("Failed to fetch books from API.");
					}
					else
					{
						var vendor2 = context.Users.FirstOrDefault(u => u.Username == "AliceVend");
						foreach (var book in data.Books)
						{
							context.Books.Add(new Book
							{
								Title = book.Title,
								Description = book.Subtitle,
								Author = _fakeAuthors[_rand.Next(_fakeAuthors.Length)],
								Price = decimal.Parse(book.Price.Replace("$", ""), CultureInfo.InvariantCulture),
								Image = book.Image,
								Category = "Informatique",
								VendorId = vendor2.Id
							});
						}
						await context.SaveChangesAsync();
					}
				}
				else
				{
					Console.WriteLine($"Erreur serveur : {response.StatusCode}");
				}
			}
			catch (HttpRequestException e)
			{
				Console.WriteLine($"Impossible de contacter l'API : {e.Message}");
			}
			catch (Exception e)
			{
				Console.WriteLine($"Erreur lors du traitement des données : {e.Message}");
			}
		}
	}
}
