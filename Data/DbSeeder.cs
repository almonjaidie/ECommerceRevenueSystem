using ECommerceRevenueSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ECommerceDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.FactSales.AnyAsync())
        {
            return;
        }

        var products = new List<DimProduct>
        {
            new() { ProductID = "P-1001", ProductName = "Wireless Mouse", Category = "Electronics", Brand = "LogiTech" },
            new() { ProductID = "P-1002", ProductName = "Mechanical Keyboard", Category = "Electronics", Brand = "KeyPro" },
            new() { ProductID = "P-1003", ProductName = "Running Shoes", Category = "Fashion", Brand = "Stride" },
            new() { ProductID = "P-1004", ProductName = "Coffee Maker", Category = "Home", Brand = "BrewMaster" },
            new() { ProductID = "P-1005", ProductName = "Water Bottle", Category = "Sports", Brand = "HydroMax" }
        };

        var customers = new List<DimCustomer>
        {
            new() { CustomerID = "C-2001", CustomerName = "Alice Johnson", Email = "alice@example.com", Location = "New York" },
            new() { CustomerID = "C-2002", CustomerName = "Brian Smith", Email = "brian@example.com", Location = "Chicago" },
            new() { CustomerID = "C-2003", CustomerName = "Carla Gomez", Email = "carla@example.com", Location = "Miami" },
            new() { CustomerID = "C-2004", CustomerName = "David Lee", Email = "david@example.com", Location = "Seattle" },
            new() { CustomerID = "C-2005", CustomerName = "Emma Brown", Email = "emma@example.com", Location = "Austin" }
        };

        var stores = new List<DimStore>
        {
            new() { StoreID = "S-3001", StoreName = "ShopEase Web", Platform = "Web", Location = "USA" },
            new() { StoreID = "S-3002", StoreName = "ShopEase Mobile", Platform = "Mobile App", Location = "USA" },
            new() { StoreID = "S-3003", StoreName = "ShopEase Marketplace", Platform = "Marketplace", Location = "Global" }
        };

        // Build date dimension for all dates used by sales (and a small range).
        var salesDates = new List<DateTime>();
        var start = new DateTime(2026, 1, 1);
        for (int i = 0; i < 30; i++)
        {
            salesDates.Add(start.AddDays(i * 3)); // spread across months/quarters
        }
        // ensure we have at least 30 distinct dates; also include a couple more recent ones
        salesDates.Add(new DateTime(2026, 4, 10));
        salesDates.Add(new DateTime(2026, 4, 15));

        var dates = salesDates
            .Distinct()
            .OrderBy(d => d)
            .Select(d => new DimDate
            {
                FullDate = d,
                Day = d.Day,
                Month = d.Month,
                MonthName = d.ToString("MMMM"),
                Quarter = (d.Month - 1) / 3 + 1,
                Year = d.Year
            })
            .ToList();

        db.DimProducts.AddRange(products);
        db.DimCustomers.AddRange(customers);
        db.DimStores.AddRange(stores);
        db.DimDates.AddRange(dates);
        await db.SaveChangesAsync();

        // Map dates by FullDate for FK assignment
        var dateMap = await db.DimDates.ToDictionaryAsync(d => d.FullDate.Date, d => d.DateKey);
        var productIds = await db.DimProducts.OrderBy(p => p.ProductKey).Select(p => p.ProductKey).ToListAsync();
        var customerIds = await db.DimCustomers.OrderBy(c => c.CustomerKey).Select(c => c.CustomerKey).ToListAsync();
        var storeIds = await db.DimStores.OrderBy(s => s.StoreKey).Select(s => s.StoreKey).ToListAsync();

        var sales = new List<FactSales>();
        // 30 deterministic sales records
        var random = new Random(42); // deterministic seed for reproducible sample data
        for (int i = 0; i < 30; i++)
        {
            var date = salesDates[i % salesDates.Count].Date;
            var productKey = productIds[i % productIds.Count];
            var customerKey = customerIds[(i * 2) % customerIds.Count];
            var storeKey = storeIds[i % storeIds.Count];

            var quantity = 1 + (i % 5); // 1-5
            var unitPrice = productKey switch
            {
                var k when k == productIds[0] => 25.00m,
                var k when k == productIds[1] => 85.00m,
                var k when k == productIds[2] => 60.00m,
                var k when k == productIds[3] => 120.00m,
                var k when k == productIds[4] => 15.00m,
                _ => 20.00m
            };
            var discount = (i % 4 == 0) ? 5.00m : (i % 3 == 0 ? 2.50m : 0m);
            var gross = quantity * unitPrice;
            var totalRevenue = gross - discount;
            // cost is 60% of gross (simple deterministic)
            var totalCost = Math.Round(gross * 0.60m, 2);
            var profit = totalRevenue - totalCost;

            sales.Add(new FactSales
            {
                DateKey = dateMap[date],
                ProductKey = productKey,
                CustomerKey = customerKey,
                StoreKey = storeKey,
                QuantitySold = quantity,
                UnitPrice = unitPrice,
                DiscountAmount = discount,
                TotalRevenue = totalRevenue,
                TotalCost = totalCost,
                Profit = profit
            });
        }

        db.FactSales.AddRange(sales);
        await db.SaveChangesAsync();
    }
}
