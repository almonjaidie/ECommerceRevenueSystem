namespace ECommerceRevenueSystem.Models;

public class FactSales
{
    public int SalesKey { get; set; }
    public int DateKey { get; set; }
    public int ProductKey { get; set; }
    public int CustomerKey { get; set; }
    public int StoreKey { get; set; }

    public int QuantitySold { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalCost { get; set; }
    public decimal Profit { get; set; }

    public DimDate? Date { get; set; }
    public DimProduct? Product { get; set; }
    public DimCustomer? Customer { get; set; }
    public DimStore? Store { get; set; }
}
