// connects your model classes to a real database.
using withEFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace withEFCore.Data
{
     public class ContosoPizzaContext : DbContext
    {
        public ContosoPizzaContext(DbContextOptions<ContosoPizzaContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null!;

        public DbSet<User> Users { get; set; } = null!;
    }

        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     // optionsBuilder.UseSqlServer(@"Your Connection String Here");
        //     optionsBuilder.UseSqlServer("Server=localhost,1433;Database=ContosoPizza;User Id=sa;Password=Password@123;TrustServerCertificate=True;");
        // }
}