using ECommerceRevenueSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ECommerceDbContext _db;
    public ProductsController(ECommerceDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<object>> GetProducts()
    {
        var items = await _db.DimProducts
            .AsNoTracking()
            .OrderBy(p => p.ProductKey)
            .Select(p => new
            {
                p.ProductKey,
                p.ProductID,
                p.ProductName,
                p.Category,
                p.Brand
            })
            .ToListAsync();
        return Ok(items);
    }
}
