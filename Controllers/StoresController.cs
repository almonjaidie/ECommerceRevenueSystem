using ECommerceRevenueSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
    private readonly ECommerceDbContext _db;
    public StoresController(ECommerceDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<object>> GetStores()
    {
        var items = await _db.DimStores
            .AsNoTracking()
            .OrderBy(s => s.StoreKey)
            .Select(s => new
            {
                s.StoreKey,
                s.StoreID,
                s.StoreName,
                s.Platform,
                s.Location
            })
            .ToListAsync();
        return Ok(items);
    }
}
