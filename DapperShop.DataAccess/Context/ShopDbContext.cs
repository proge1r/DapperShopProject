using DapperShop.DataAccess.DeletedLogs;
using DapperShop.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DapperShop.DataAccess.Context;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderProduct> OrderProducts { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<DeletedProduct> DeletedProducts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderProduct>()
            .HasKey(op => new { op.OrderId, op.ProductId });

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(10, 2)");

        modelBuilder.Entity<DeletedProduct>()
            .Property(p => p.Price)
            .HasColumnType("decimal(10, 2)");
    }
}