using ECommerceRevenueSystem.Data;
using ECommerceRevenueSystem.DTOs;
using ECommerceRevenueSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ECommerceDbContext _db;

    public SalesController(ECommerceDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SaleResponseDto>>> GetSales()
    {
        var sales = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Date)
            .Include(s => s.Product)
            .Include(s => s.Customer)
            .Include(s => s.Store)
            .OrderByDescending(s => s.SalesKey)
            .Select(s => ToDto(s))
            .ToListAsync();

        return Ok(sales);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SaleResponseDto>> GetSale(int id)
    {
        var sale = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Date)
            .Include(s => s.Product)
            .Include(s => s.Customer)
            .Include(s => s.Store)
            .FirstOrDefaultAsync(s => s.SalesKey == id);

        if (sale == null) return NotFound(new { message = $"Sale with id {id} not found." });

        return Ok(ToDto(sale));
    }

    [HttpPost]
    public async Task<ActionResult<SaleResponseDto>> CreateSale([FromBody] SaleCreateUpdateDto dto)
    {
        var validationError = await ValidateForeignKeys(dto);
        if (validationError != null) return BadRequest(new { message = validationError });

        var gross = dto.QuantitySold * dto.UnitPrice;
        if (dto.DiscountAmount > gross)
        {
            return BadRequest(new { message = "DiscountAmount cannot exceed gross sales (QuantitySold * UnitPrice)." });
        }

        var sale = new FactSales
        {
            DateKey = dto.DateKey,
            ProductKey = dto.ProductKey,
            CustomerKey = dto.CustomerKey,
            StoreKey = dto.StoreKey,
            QuantitySold = dto.QuantitySold,
            UnitPrice = dto.UnitPrice,
            DiscountAmount = dto.DiscountAmount,
            TotalCost = dto.TotalCost
        };

        ApplyCalculations(sale);

        _db.FactSales.Add(sale);
        await _db.SaveChangesAsync();

        var created = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Date)
            .Include(s => s.Product)
            .Include(s => s.Customer)
            .Include(s => s.Store)
            .FirstAsync(s => s.SalesKey == sale.SalesKey);

        return CreatedAtAction(nameof(GetSale), new { id = sale.SalesKey }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SaleResponseDto>> UpdateSale(int id, [FromBody] SaleCreateUpdateDto dto)
    {
        var sale = await _db.FactSales.FirstOrDefaultAsync(s => s.SalesKey == id);
        if (sale == null) return NotFound(new { message = $"Sale with id {id} not found." });

        var validationError = await ValidateForeignKeys(dto);
        if (validationError != null) return BadRequest(new { message = validationError });

        var gross = dto.QuantitySold * dto.UnitPrice;
        if (dto.DiscountAmount > gross)
        {
            return BadRequest(new { message = "DiscountAmount cannot exceed gross sales (QuantitySold * UnitPrice)." });
        }

        sale.DateKey = dto.DateKey;
        sale.ProductKey = dto.ProductKey;
        sale.CustomerKey = dto.CustomerKey;
        sale.StoreKey = dto.StoreKey;
        sale.QuantitySold = dto.QuantitySold;
        sale.UnitPrice = dto.UnitPrice;
        sale.DiscountAmount = dto.DiscountAmount;
        sale.TotalCost = dto.TotalCost;
        ApplyCalculations(sale);

        await _db.SaveChangesAsync();

        var updated = await _db.FactSales
            .AsNoTracking()
            .Include(s => s.Date)
            .Include(s => s.Product)
            .Include(s => s.Customer)
            .Include(s => s.Store)
            .FirstAsync(s => s.SalesKey == id);

        return Ok(ToDto(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSale(int id)
    {
        var sale = await _db.FactSales.FirstOrDefaultAsync(s => s.SalesKey == id);
        if (sale == null) return NotFound(new { message = $"Sale with id {id} not found." });

        _db.FactSales.Remove(sale);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static void ApplyCalculations(FactSales sale)
    {
        var gross = sale.QuantitySold * sale.UnitPrice;
        sale.TotalRevenue = gross - sale.DiscountAmount;
        sale.Profit = sale.TotalRevenue - sale.TotalCost;
    }

    private async Task<string?> ValidateForeignKeys(SaleCreateUpdateDto dto)
    {
        if (!await _db.DimDates.AnyAsync(d => d.DateKey == dto.DateKey))
            return $"DateKey {dto.DateKey} does not exist.";
        if (!await _db.DimProducts.AnyAsync(p => p.ProductKey == dto.ProductKey))
            return $"ProductKey {dto.ProductKey} does not exist.";
        if (!await _db.DimCustomers.AnyAsync(c => c.CustomerKey == dto.CustomerKey))
            return $"CustomerKey {dto.CustomerKey} does not exist.";
        if (!await _db.DimStores.AnyAsync(s => s.StoreKey == dto.StoreKey))
            return $"StoreKey {dto.StoreKey} does not exist.";
        return null;
    }

    private static SaleResponseDto ToDto(FactSales s) => new()
    {
        SalesKey = s.SalesKey,
        DateKey = s.DateKey,
        Date = s.Date?.FullDate.ToString("yyyy-MM-dd") ?? string.Empty,
        ProductKey = s.ProductKey,
        ProductName = s.Product?.ProductName ?? string.Empty,
        Category = s.Product?.Category ?? string.Empty,
        CustomerKey = s.CustomerKey,
        CustomerName = s.Customer?.CustomerName ?? string.Empty,
        StoreKey = s.StoreKey,
        StoreName = s.Store?.StoreName ?? string.Empty,
        QuantitySold = s.QuantitySold,
        UnitPrice = s.UnitPrice,
        DiscountAmount = s.DiscountAmount,
        TotalRevenue = s.TotalRevenue,
        TotalCost = s.TotalCost,
        Profit = s.Profit
    };
}
