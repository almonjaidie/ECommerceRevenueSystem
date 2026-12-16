namespace ECommerceRevenueSystem.Models;

public class DimProduct
{
    public int ProductKey { get; set; }
    public string ProductID { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;

    public ICollection<FactSales> Sales { get; set; } = new List<FactSales>();
}
