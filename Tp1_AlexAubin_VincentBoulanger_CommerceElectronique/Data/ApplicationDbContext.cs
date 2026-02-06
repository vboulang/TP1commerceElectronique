using Microsoft.EntityFrameworkCore;
using Tp1_CommerceElectronique.Models;

namespace Tp1_CommerceElectronique.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Le Petit Prince", Author = "Antoine de Saint-Exupéry", Price = 12.99m, Description = "Un classique de la littérature.", Image = "/img/petitprince.jpg", Category = "Roman" },
                new Book { Id = 2, Title = "1984", Author = "George Orwell", Price = 15.50m, Description = "Dystopie célèbre.", Image = "/img/1984.jpg", Category = "Roman" }
            );
        }


    }

}
