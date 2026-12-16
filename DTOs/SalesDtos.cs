using System.ComponentModel.DataAnnotations;

namespace ECommerceRevenueSystem.DTOs;

public class SaleCreateUpdateDto
{
    [Required]
    public int DateKey { get; set; }

    [Required]
    public int ProductKey { get; set; }

    [Required]
    public int CustomerKey { get; set; }

    [Required]
    public int StoreKey { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "QuantitySold must be at least 1.")]
    public int QuantitySold { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "UnitPrice must be greater than 0.")]
    public decimal UnitPrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "DiscountAmount cannot be negative.")]
    public decimal DiscountAmount { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "TotalCost cannot be negative.")]
    public decimal TotalCost { get; set; }
}

public class SaleResponseDto
{
    public int SalesKey { get; set; }
    public int DateKey { get; set; }
    public string Date { get; set; } = string.Empty;
    public int ProductKey { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int CustomerKey { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int StoreKey { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalCost { get; set; }
    public decimal Profit { get; set; }
}
