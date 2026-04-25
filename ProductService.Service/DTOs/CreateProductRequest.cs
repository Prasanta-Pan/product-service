using System.ComponentModel.DataAnnotations;

namespace ProductService.Service.DTOs;

public class CreateProductRequest
{
    [Required]
    [MaxLength(100)]
    public string ProductCategory { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? BrandName { get; set; }

    [Required]
    [MaxLength(100)]
    public string Manufacturer { get; set; } = string.Empty;

    public DateOnly? ManufactureDate { get; set; }

    [MaxLength(100)]
    public string? ProductOrigin { get; set; }

    public DateOnly? ProductExpiry { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than zero.")]
    public decimal UnitPrice { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "USD";

    [MaxLength(20)]
    [RegularExpression("^(AVAILABLE|SOLD|BOOKED)$",
        ErrorMessage = "Status must be one of: AVAILABLE, SOLD, BOOKED.")]
    public string Status { get; set; } = "AVAILABLE";

    public DateOnly? Warranty { get; set; }

    [MaxLength(100)]
    public string? LastUpdatedBy { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; } = 0;

    public string? Description { get; set; }

    [MaxLength(50)]
    public string? Sku { get; set; }

    [MaxLength(500)]
    [Url(ErrorMessage = "ImageUrl must be a valid URL.")]
    public string? ImageUrl { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? WeightKg { get; set; }
}
