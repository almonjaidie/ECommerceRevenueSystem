using ECommerceRevenueSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly ECommerceDbContext _db;

    public AnalyticsController(ECommerceDbContext db)
    {
        _db = db;
    }

    [HttpGet("total-revenue")]
    public async Task<ActionResult<object>> GetTotalRevenue()
    {
        var totalRevenue = await _db.FactSales.SumAsync(s => (decimal?)s.TotalRevenue) ?? 0m;
        return Ok(new { totalRevenue });
    }

    [HttpGet("total-profit")]
    public async Task<ActionResult<object>> GetTotalProfit()
    {
        var totalProfit = await _db.FactSales.SumAsync(s => (decimal?)s.Profit) ?? 0m;
        return Ok(new { totalProfit });
    }

    [HttpGet("total-sales")]
    public async Task<ActionResult<object>> GetTotalSales()
    {
        var totalSales = await _db.FactSales.CountAsync();
        var totalUnitsSold = await _db.FactSales.SumAsync(s => (int?)s.QuantitySold) ?? 0;
        return Ok(new { totalSales, totalUnitsSold });
    }

    [HttpGet("summary")]
    public async Task<ActionResult<object>> GetSummary()
    {
        var totalRevenue = await _db.FactSales.SumAsync(s => (decimal?)s.TotalRevenue) ?? 0m;
        var totalProfit = await _db.FactSales.SumAsync(s => (decimal?)s.Profit) ?? 0m;
        var totalSales = await _db.FactSales.CountAsync();
        var totalUnitsSold = await _db.FactSales.SumAsync(s => (int?)s.QuantitySold) ?? 0;
        var totalCustomers = await _db.DimCustomers.CountAsync();
        var totalProducts = await _db.DimProducts.CountAsync();
        var totalStores = await _db.DimStores.CountAsync();
        var avgOrderValue = totalSales > 0 ? Math.Round(totalRevenue / totalSales, 2) : 0m;

        return Ok(new
        {
            totalRevenue,
            totalProfit,
            totalSales,
            totalUnitsSold,
            totalCustomers,
            totalProducts,
            totalStores,
            avgOrderValue
        });
    }

    [HttpGet("monthly-revenue")]
    public async Task<ActionResult<object>> GetMonthlyRevenue()
    {
        var data = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Date)
            .GroupBy(s => new { s.Date!.Year, s.Date.Month, s.Date.MonthName })
            .Select(g => new
            {
                year = g.Key.Year,
                month = g.Key.Month,
                monthName = g.Key.MonthName,
                totalRevenue = g.Sum(x => x.TotalRevenue),
                totalProfit = g.Sum(x => x.Profit),
                salesCount = g.Count()
            })
            .OrderBy(x => x.year)
            .ThenBy(x => x.month)
            .ToListAsync();

        // Format label for chart friendliness
        var result = data.Select(x => new
        {
            x.year,
            x.month,
            x.monthName,
            label = $"{x.monthName.Substring(0, 3)} {x.year}",
            x.totalRevenue,
            x.totalProfit,
            x.salesCount
        });

        return Ok(result);
    }

    [HttpGet("top-products")]
    public async Task<ActionResult<object>> GetTopProducts()
    {
        var data = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Product)
            .GroupBy(s => new { s.ProductKey, s.Product!.ProductName, s.Product.Category })
            .Select(g => new
            {
                productKey = g.Key.ProductKey,
                productName = g.Key.ProductName,
                category = g.Key.Category,
                totalQuantitySold = g.Sum(x => x.QuantitySold),
                totalRevenue = g.Sum(x => x.TotalRevenue),
                totalProfit = g.Sum(x => x.Profit)
            })
            .OrderByDescending(x => x.totalRevenue)
            .Take(5)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("revenue-by-category")]
    public async Task<ActionResult<object>> GetRevenueByCategory()
    {
        var data = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Product)
            .GroupBy(s => s.Product!.Category)
            .Select(g => new
            {
                category = g.Key,
                totalRevenue = g.Sum(x => x.TotalRevenue),
                totalProfit = g.Sum(x => x.Profit),
                totalUnitsSold = g.Sum(x => x.QuantitySold)
            })
            .OrderByDescending(x => x.totalRevenue)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("revenue-by-store")]
    public async Task<ActionResult<object>> GetRevenueByStore()
    {
        var data = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Store)
            .GroupBy(s => new { s.StoreKey, s.Store!.StoreName, s.Store.Platform })
            .Select(g => new
            {
                storeKey = g.Key.StoreKey,
                storeName = g.Key.StoreName,
                platform = g.Key.Platform,
                totalRevenue = g.Sum(x => x.TotalRevenue),
                totalProfit = g.Sum(x => x.Profit),
                salesCount = g.Count(),
                totalUnitsSold = g.Sum(x => x.QuantitySold)
            })
            .OrderByDescending(x => x.totalRevenue)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("top-customers")]
    public async Task<ActionResult<object>> GetTopCustomers()
    {
        var data = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Customer)
            .GroupBy(s => new { s.CustomerKey, s.Customer!.CustomerName, s.Customer.Location })
            .Select(g => new
            {
                customerKey = g.Key.CustomerKey,
                customerName = g.Key.CustomerName,
                location = g.Key.Location,
                totalRevenue = g.Sum(x => x.TotalRevenue),
                totalProfit = g.Sum(x => x.Profit),
                orderCount = g.Count()
            })
            .OrderByDescending(x => x.totalRevenue)
            .Take(5)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("recent-sales")]
    public async Task<ActionResult<object>> GetRecentSales([FromQuery] int count = 5)
    {
        var take = Math.Clamp(count, 1, 50);
        var data = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Date)
            .Include(s => s.Product)
            .Include(s => s.Customer)
            .Include(s => s.Store)
            .OrderByDescending(s => s.Date!.FullDate)
            .ThenByDescending(s => s.SalesKey)
            .Take(take)
            .Select(s => new
            {
                salesKey = s.SalesKey,
                date = s.Date!.FullDate.ToString("yyyy-MM-dd"),
                productName = s.Product!.ProductName,
                customerName = s.Customer!.CustomerName,
                storeName = s.Store!.StoreName,
                quantitySold = s.QuantitySold,
                totalRevenue = s.TotalRevenue,
                profit = s.Profit
            })
            .ToListAsync();

        return Ok(data);
    }
}
