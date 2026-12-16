namespace ECommerceRevenueSystem.Models;

public class DimStore
{
    public int StoreKey { get; set; }
    public string StoreID { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    public ICollection<FactSales> Sales { get; set; } = new List<FactSales>();
}
