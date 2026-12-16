using ECommerceRevenueSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ECommerceDbContext _db;
    public CustomersController(ECommerceDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<object>> GetCustomers()
    {
        var items = await _db.DimCustomers
            .AsNoTracking()
            .OrderBy(c => c.CustomerKey)
            .Select(c => new
            {
                c.CustomerKey,
                c.CustomerID,
                c.CustomerName,
                c.Email,
                c.Location
            })
            .ToListAsync();
        return Ok(items);
    }
}
