using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using ShopAPI.Models;


namespace ShopAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) 
        { 
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //validacia

            modelBuilder.Entity<Product>()
                .HasCheckConstraint("CK_Product_Stock", "Stock >= 0");

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Laptop"},
                new Category { Id = 2, Name = "Smartphones" },
                new Category { Id = 3, Name = "Tablets" },
                new Category { Id = 4, Name = "Accessories" }

               
                );
            modelBuilder.Entity<Product>().HasData(

                new Product { Id = 1, Name = "Apple MacBook Pro 14", Price = 1500, Stock = 10, CategoryId = 1  },
                new Product { Id = 2, Name = "ASUS ROG G14", Price = 1800, Stock = 7, CategoryId = 1 },
                new Product { Id = 3, Name = "Lenovo ThinkPad X1", Price = 1200, Stock = 5, CategoryId = 1 },
                new Product { Id = 4, Name = "Apple iphone 15 pro max", Price = 1000, Stock = 20, CategoryId = 2},
                new Product { Id = 5, Name = "Samsung Galaxy S24 Ultra", Price = 900, Stock = 9, CategoryId = 2 },
                new Product { Id = 6, Name = "Xiaomi 14 pro", Price = 800, Stock = 15, CategoryId = 2},
                new Product { Id = 7, Name = "Ipad 12 pro", Price = 1100, Stock = 8, CategoryId = 3 },
                new Product { Id = 8, Name = "Samsung Tab S9", Stock = 11, CategoryId = 3 }



                );  


        }
        
         




    }
}
