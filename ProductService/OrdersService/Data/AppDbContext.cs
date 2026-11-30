using Microsoft.EntityFrameworkCore;
using OrderService.Models;


namespace OrdersService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 1,
                    CustomerId = 101,
                    TotalAmount = 2500,
                    Status = "Pending",
                    OrderDate = new DateTime(2026, 1, 1)
                },
                new Order
                {
                    Id = 2,
                    CustomerId = 102,
                    TotalAmount = 5000,
                    Status = "Completed",
                    OrderDate = new DateTime(2026, 1, 2)
                }
            );
        }
    }
}