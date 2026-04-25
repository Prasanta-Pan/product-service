using Microsoft.EntityFrameworkCore;
using ProductService.Data.Entities;

namespace ProductService.Data.Context;

public class ProductDbContext(DbContextOptions<ProductDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("ecommerce");

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products", "ecommerce");

            entity.HasKey(e => e.ProductId);

            entity.Property(e => e.ProductId)
                  .HasColumnName("product_id")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.ProductCategory)
                  .HasColumnName("product_category")
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.ProductName)
                  .HasColumnName("product_name")
                  .HasMaxLength(200)
                  .IsRequired();

            entity.Property(e => e.BrandName)
                  .HasColumnName("brand_name")
                  .HasMaxLength(100);

            entity.Property(e => e.Manufacturer)
                  .HasColumnName("manufacturer")
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.ManufactureDate)
                  .HasColumnName("manufacture_date");

            entity.Property(e => e.ProductOrigin)
                  .HasColumnName("product_origin")
                  .HasMaxLength(100);

            entity.Property(e => e.ProductExpiry)
                  .HasColumnName("product_expiry");

            entity.Property(e => e.UnitPrice)
                  .HasColumnName("unit_price")
                  .HasColumnType("numeric(10,2)")
                  .IsRequired();

            entity.Property(e => e.Currency)
                  .HasColumnName("currency")
                  .HasMaxLength(3)
                  .HasDefaultValue("USD");

            entity.Property(e => e.Status)
                  .HasColumnName("status")
                  .HasMaxLength(20)
                  .HasDefaultValue("AVAILABLE");

            entity.HasCheckConstraint("chk_status",
                "status IN ('AVAILABLE', 'SOLD', 'BOOKED')");

            entity.Property(e => e.Warranty)
                  .HasColumnName("warranty");

            entity.Property(e => e.LastUpdate)
                  .HasColumnName("last_update")
                  .HasDefaultValueSql("NOW()");

            entity.Property(e => e.LastUpdatedBy)
                  .HasColumnName("last_updated_by")
                  .HasMaxLength(100);

            entity.Property(e => e.StockQuantity)
                  .HasColumnName("stock_quantity")
                  .HasDefaultValue(0);

            entity.Property(e => e.Description)
                  .HasColumnName("description");

            entity.Property(e => e.Sku)
                  .HasColumnName("sku")
                  .HasMaxLength(50);

            entity.HasIndex(e => e.Sku)
                  .IsUnique()
                  .HasFilter("sku IS NOT NULL");

            entity.Property(e => e.ImageUrl)
                  .HasColumnName("image_url")
                  .HasMaxLength(500);

            entity.Property(e => e.WeightKg)
                  .HasColumnName("weight_kg")
                  .HasColumnType("numeric(8,2)");
        });
    }
}
