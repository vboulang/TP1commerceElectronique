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
			modelBuilder.Entity<Book>().Property(b => b.Price).HasColumnType("decimal(18,2)");
			modelBuilder.Entity<Order>().Property(o => o.Total).HasColumnType("decimal(18,2)");
			modelBuilder.Entity<OrderItem>().Property(oi => oi.Price).HasColumnType("decimal(18,2)");
		}


    }

}
