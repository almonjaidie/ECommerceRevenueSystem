namespace ECommerceRevenueSystem.Models;

public class DimCustomer
{
    public int CustomerKey { get; set; }
    public string CustomerID { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    public ICollection<FactSales> Sales { get; set; } = new List<FactSales>();
}
