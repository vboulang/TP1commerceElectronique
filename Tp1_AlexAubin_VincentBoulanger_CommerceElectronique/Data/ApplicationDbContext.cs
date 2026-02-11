using Microsoft.EntityFrameworkCore;
using Tp1_CommerceElectronique.Models;

namespace Tp1_CommerceElectronique.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Le Petit Prince", Author = "Antoine de Saint-Exupéry", Price = 12.99m, Description = "Un classique de la littérature.", Image = "/img/petitprince.jpg", Category = "Roman" },
                new Book { Id = 2, Title = "1984", Author = "George Orwell", Price = 15.50m, Description = "Dystopie célèbre.", Image = "/img/1984.jpg", Category = "Roman" },
                new Book { Id = 3, Title = "Le Comte de Monte-Cristo", Author = "Alexandre Dumas", Price = 20.00m, Description = "Aventure et vengeance.", Image = "/img/montecristo.jpg", Category = "Aventure" },
                new Book { Id = 4, Title = "Harry Potter à l'école des sorciers", Author = "J.K. Rowling", Price = 18.99m, Description = "Magie et aventures.", Image = "/img/harrypotter1.jpg", Category = "Fantastique" },
                new Book { Id = 5, Title = "Sapiens", Author = "Yuval Noah Harari", Price = 22.00m, Description = "Histoire de l'humanité.", Image = "/img/sapiens.jpg", Category = "Documentaire" },
                new Book { Id = 6, Title = "Le Seigneur des Anneaux", Author = "J.R.R. Tolkien", Price = 30.00m, Description = "Épopée fantastique.", Image = "/img/seigneurdesanneaux.jpg", Category = "Fantastique" }
            );
        }


    }

}
