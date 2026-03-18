using System;
using System.Linq;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.EntityFrameworkCore;
using DapperShop.DataAccess.Context;
using DapperShop.DataAccess.Models;

namespace DapperShop.DataAccess;

internal class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=.\\SQLEXPRESS;Database=DapperShop;Trusted_Connection=True;TrustServerCertificate=True;";

        Console.WriteLine("--- Dapper: Updating Price for Least Sold Product ---");
        using (IDbConnection db = new SqlConnection(connectionString))
        {
            var parameters = new DynamicParameters();
            parameters.Add("@IncreasePercentage", 10.00m);

            var result = db.Query<Product>(
                "UpdatePriceForLeastSoldProduct",
                parameters,
                commandType: CommandType.StoredProcedure
            ).FirstOrDefault();

            if (result != null)
            {
                Console.WriteLine($"Updated Product: {result.Name} | New Price: {result.Price}");
            }
        }

        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        Console.WriteLine("\n--- EF Core: Products List via FromSqlRaw ---");
        using (var context = new ShopDbContext(options))
        {
            var products = context.Products
                .FromSqlRaw("SELECT * FROM Products")
                .AsNoTracking()
                .Include(p => p.Category)
                .ToList();

            foreach (var p in products)
            {
                Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Category: {p.Category?.Name} | Price: {p.Price}");
            }
        }

        Console.WriteLine("\n--- EF Core: Deleted Products Audit Log ---");
        using (var context = new ShopDbContext(options))
        {
            var logs = context.DeletedProducts
                .FromSqlRaw("SELECT * FROM DeletedProducts")
                .AsNoTracking()
                .ToList();

            if (!logs.Any())
            {
                Console.WriteLine("No deleted products found in audit table.");
            }
            else
            {
                foreach (var log in logs)
                {
                    Console.WriteLine($"[LOG] Removed ID: {log.Id} | Name: {log.Name} | Deleted At: {log.DeletedAt}");
                }
            }
        }
    }
}