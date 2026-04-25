namespace ProductService.Service.DTOs;

public class ProductDto
{
    public long ProductId { get; set; }
    public string ProductCategory { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public DateOnly? ManufactureDate { get; set; }
    public string? ProductOrigin { get; set; }
    public DateOnly? ProductExpiry { get; set; }
    public decimal UnitPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public string Status { get; set; } = "AVAILABLE";
    public DateOnly? Warranty { get; set; }
    public DateTime LastUpdate { get; set; }
    public string? LastUpdatedBy { get; set; }
    public int StockQuantity { get; set; }
    public string? Description { get; set; }
    public string? Sku { get; set; }
    public string? ImageUrl { get; set; }
    public decimal? WeightKg { get; set; }
}
