using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Core.Models;

namespace OrderManagement.Core.Data
{
    /// <summary>
    /// Entity Framework DbContext cho Order Management
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Price).HasPrecision(18, 2);
                entity.HasIndex(p => p.Name).IsUnique();
            });

            // Configure Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.CreatedDate).IsRequired();
                entity.Property(o => o.CustomerName).HasMaxLength(100);
                entity.Property(o => o.CustomerEmail).HasMaxLength(100);
            });

            // Configure OrderItem
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                
                // Foreign key to Order
                entity.HasOne(oi => oi.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Foreign key to Product
                entity.HasOne(oi => oi.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(oi => oi.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(oi => oi.Quantity).IsRequired();
                
                // Composite unique index to prevent duplicate product in same order
                entity.HasIndex(oi => new { oi.OrderId, oi.ProductId }).IsUnique();
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Product A", Price = 10.50m, Description = "Description for Product A" },
                new Product { Id = 2, Name = "Product B", Price = 15.75m, Description = "Description for Product B" },
                new Product { Id = 3, Name = "Product C", Price = 8.25m, Description = "Description for Product C" }
            );
        }
    }
}
