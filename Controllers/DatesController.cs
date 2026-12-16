using ECommerceRevenueSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatesController : ControllerBase
{
    private readonly ECommerceDbContext _db;
    public DatesController(ECommerceDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<object>> GetDates()
    {
        var items = await _db.DimDates
            .AsNoTracking()
            .OrderBy(d => d.FullDate)
            .Select(d => new
            {
                d.DateKey,
                fullDate = d.FullDate.ToString("yyyy-MM-dd"),
                d.Day,
                d.Month,
                d.MonthName,
                d.Quarter,
                d.Year
            })
            .ToListAsync();
        return Ok(items);
    }
}
