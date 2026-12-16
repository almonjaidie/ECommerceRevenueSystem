namespace ECommerceRevenueSystem.Models;

public class DimDate
{
    public int DateKey { get; set; }
    public DateTime FullDate { get; set; }
    public int Day { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public int Quarter { get; set; }
    public int Year { get; set; }

    public ICollection<FactSales> Sales { get; set; } = new List<FactSales>();
}
