using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EasyGames.Models;

namespace EasyGames.Data
{
    /// <summary>
    /// Central EF Core database context for the Easy Games application.
    /// Manages all database tables (DbSets) and relationships.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ============================
        //  USER & COMMUNICATION TABLES
        // ============================

        public DbSet<Message> Messages { get; set; }
        public DbSet<EmailGroup> EmailGroups { get; set; }
        public DbSet<CustomerStatusHistory> CustomerStatusHistories { get; set; }

        // ============================
        //  PRODUCT CATALOG TABLES
        // ============================

        public DbSet<Product> Products { get; set; }

        // ============================
        //  ONLINE SHOPPING TABLES
        // ============================

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // ============================
        //  SHOPFRONT / POS TABLES
        // ============================

        public DbSet<Shop> Shops { get; set; }
        public DbSet<ShopStock> ShopStocks { get; set; }
        public DbSet<ShopSale> ShopSales { get; set; }
        public DbSet<ShopSaleItem> ShopSaleItems { get; set; }

        // ============================
        //  MODEL CONFIGURATION SECTION
        // ============================

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ---- CART RELATIONSHIPS ----
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---- ORDER RELATIONSHIPS ----
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---- SHOP RELATIONSHIPS ----
            builder.Entity<ShopStock>()
                .HasOne(ss => ss.Shop)
                .WithMany(s => s.ShopStocks)
                .HasForeignKey(ss => ss.ShopId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ShopSaleItem>()
                .HasOne(si => si.ShopSale)
                .WithMany(s => s.Items)
                .HasForeignKey(si => si.ShopSaleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
