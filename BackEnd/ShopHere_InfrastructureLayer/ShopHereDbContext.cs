using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopHere_DomainLayer.Entities.Cart;
using ShopHere_DomainLayer.Entities.Catalog;
using ShopHere_DomainLayer.Entities.Customer;
using ShopHere_DomainLayer.Entities.Identity;
using ShopHere_DomainLayer.Entities.Notifications;
using ShopHere_DomainLayer.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_InfrastructureLayer
{
    public class ShopHereDbContext:IdentityDbContext<ApplicationUser>
    {
        public ShopHereDbContext(DbContextOptions<ShopHereDbContext> options) : base(options) { }
        // Catalog
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        // Orders
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Shipment> Shipments { get; set; }

        // Cart
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        // Customer
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Address> Addresses { get; set; }

        // Notifications
        public DbSet<Notification> Notifications { get; set; }
        //Refresh token

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Category ↔ Product (One-to-Many)
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Order ↔ ApplicationUser (One-to-Many)
            builder.Entity<Order>()
                .HasOne(o => o.User)                // Each order belongs to one user
                .WithMany(u => u.Orders)            // A user can have many orders
                .HasForeignKey(o => o.UserId)       // FK column in Orders table
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

            // 🔹 ShoppingCart ↔ ApplicationUser (One-to-One)
            builder.Entity<ShoppingCart>()
                .HasOne(c => c.User)                // Each cart belongs to one user
                .WithOne(u => u.ShoppingCart)       // Each user has one cart
                .HasForeignKey<ShoppingCart>(c => c.UserId);

            // 🔹 Review ↔ ApplicationUser (One-to-Many)
            builder.Entity<Review>()
                .HasOne(r => r.User)                // Each review belongs to one user
                .WithMany(u => u.Reviews)           // A user can write many reviews
                .HasForeignKey(r => r.UserId);

            // 🔹 Wishlist ↔ ApplicationUser (One-to-Many)
            builder.Entity<Wishlist>()
                .HasOne(w => w.User)                // Each wishlist belongs to one user
                .WithMany(u => u.Wishlists)         // A user can have multiple wishlists
                .HasForeignKey(w => w.UserId);

            // 🔹 ProductImage ↔ Product (One-to-Many)
            builder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId);

            // 🔹 Shipment ↔ Order (One-to-One)
            builder.Entity<Shipment>()
                .HasOne(s => s.Order)
                .WithOne(o => o.Shipment)
                .HasForeignKey<Shipment>(s => s.OrderId);

            // 🔹 Address ↔ ApplicationUser (One-to-Many)
            builder.Entity<Address>()
                .HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId);

            // 🔹 Seeding Roles (Admin, Customer)
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Name = "Customer", NormalizedName = "CUSTOMER" }
            );

            // 🔹 Seeding Categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Clothing" },
                new Category { Id = 3, Name = "Books" }
            );
        }

    }
}
