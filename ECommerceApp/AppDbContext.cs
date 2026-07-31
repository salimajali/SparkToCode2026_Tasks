using ECommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Product> Products { get; set; } = null!;

        public DbSet<Order> Orders { get; set; } = null!;

        public DbSet<OrderProduct> OrderProducts { get; set; } = null!;

        public DbSet<Review> Reviews { get; set; } = null!;


        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=LAPTOP-053C46HP\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }


        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<User>()
                .HasIndex(user => user.Email)
                .IsUnique();


            modelBuilder.Entity<Product>()
                .Property(product => product.Price)
                .HasColumnType("decimal(10,2)");


            
            modelBuilder.Entity<Product>()
                .HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId);


            
            modelBuilder.Entity<Order>()
                .HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId);


            
            modelBuilder.Entity<OrderProduct>()
                .HasKey(orderProduct => new
                {
                    orderProduct.OrderId,
                    orderProduct.ProductId
                });


            
            modelBuilder.Entity<OrderProduct>()
                .HasOne(orderProduct => orderProduct.Order)
                .WithMany(order => order.OrderProducts)
                .HasForeignKey(orderProduct => orderProduct.OrderId);


            
            modelBuilder.Entity<OrderProduct>()
                .HasOne(orderProduct => orderProduct.Product)
                .WithMany(product => product.OrderProducts)
                .HasForeignKey(orderProduct => orderProduct.ProductId);


            
            modelBuilder.Entity<Order>()
                .HasOne(order => order.Review)
                .WithOne(review => review.Order)
                .HasForeignKey<Review>(
                    review => review.OrderId
                );


            
            modelBuilder.Entity<Review>()
                .HasIndex(review => review.OrderId)
                .IsUnique();
        }
    }
}