using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options) {
        
          
          
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "Dell Laptop",
                    Price = 55000,
                    Quantity = 10,
                    Category = "Electronics",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 1, 1)
                },
                new Product
                {
                    Id = 2,
                    Name = "Mobile",
                    Description = "Samsung Mobile",
                    Price = 25000,
                    Quantity = 20,
                    Category = "Electronics",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 1, 1)
                },
                new Product
                {
                    Id = 3,
                    Name = "Keyboard",
                    Description = "Wireless Keyboard",
                    Price = 1500,
                    Quantity = 15,
                    Category = "Accessories",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 1, 1)
                }
            );
        }



        public DbSet<Product> Products { get; set; }
    }
}
