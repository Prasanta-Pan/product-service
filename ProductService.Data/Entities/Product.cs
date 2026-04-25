using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductService.Data.Entities;

[Table("products", Schema = "ecommerce")]
public class Product
{
    [Key]
    [Column("product_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("product_category")]
    public string ProductCategory { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("product_name")]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("brand_name")]
    public string? BrandName { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("manufacturer")]
    public string Manufacturer { get; set; } = string.Empty;

    [Column("manufacture_date")]
    public DateOnly? ManufactureDate { get; set; }

    [MaxLength(100)]
    [Column("product_origin")]
    public string? ProductOrigin { get; set; }

    [Column("product_expiry")]
    public DateOnly? ProductExpiry { get; set; }

    [Required]
    [Column("unit_price", TypeName = "numeric(10,2)")]
    public decimal UnitPrice { get; set; }

    [MaxLength(3)]
    [Column("currency")]
    public string Currency { get; set; } = "USD";

    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "AVAILABLE";

    [Column("warranty")]
    public DateOnly? Warranty { get; set; }

    [Column("last_update")]
    public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    [Column("last_updated_by")]
    public string? LastUpdatedBy { get; set; }

    [Column("stock_quantity")]
    public int StockQuantity { get; set; } = 0;

    [Column("description")]
    public string? Description { get; set; }

    [MaxLength(50)]
    [Column("sku")]
    public string? Sku { get; set; }

    [MaxLength(500)]
    [Column("image_url")]
    public string? ImageUrl { get; set; }

    [Column("weight_kg", TypeName = "numeric(8,2)")]
    public decimal? WeightKg { get; set; }
}
