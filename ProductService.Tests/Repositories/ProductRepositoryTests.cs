using Microsoft.EntityFrameworkCore;
using ProductService.Data.Context;
using ProductService.Data.Entities;
using ProductService.Data.Repositories;
using Xunit;

namespace ProductService.Tests.Repositories;

public class ProductRepositoryTests : IDisposable
{
    private readonly ProductDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ProductDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ProductDbContext(options);
        _repository = new ProductRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private static Product CreateSampleProduct(string? sku = null, string name = "Test Product") =>
        new()
        {
            ProductCategory = "Electronics",
            ProductName = name,
            Manufacturer = "TestCorp",
            UnitPrice = 99.99m,
            Currency = "USD",
            Status = "AVAILABLE",
            StockQuantity = 10,
            Sku = sku,
            LastUpdate = DateTime.UtcNow
        };

    [Fact]
    public void Add_ValidProduct_ReturnsProductWithId()
    {
        // Arrange
        var product = CreateSampleProduct("SKU-ADD-001");

        // Act
        var result = _repository.Add(product);

        // Assert
        Assert.True(result.ProductId > 0);
        Assert.Equal("Test Product", result.ProductName);
        Assert.Equal("SKU-ADD-001", result.Sku);
    }

    [Fact]
    public void GetById_ExistingProduct_ReturnsProduct()
    {
        // Arrange
        var product = CreateSampleProduct("SKU-GET-001");
        _context.Products.Add(product);
        _context.SaveChanges();

        // Act
        var result = _repository.GetById(product.ProductId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.ProductId, result.ProductId);
        Assert.Equal("Test Product", result.ProductName);
    }

    [Fact]
    public void GetById_NonExistentProduct_ReturnsNull()
    {
        // Act
        var result = _repository.GetById(99999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetAll_WithMultipleProducts_ReturnsPagedResults()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            _context.Products.Add(CreateSampleProduct($"SKU-ALL-{i:000}", $"Product {i}"));
        }
        _context.SaveChanges();

        // Act - page 1, size 3
        var page1 = _repository.GetAll(1, 3, out int totalCount1);

        // Assert
        Assert.Equal(5, totalCount1);
        Assert.Equal(3, page1.Count);
    }

    [Fact]
    public void GetAll_SecondPage_ReturnsRemainingProducts()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            _context.Products.Add(CreateSampleProduct($"SKU-PAGE-{i:000}", $"Product {i}"));
        }
        _context.SaveChanges();

        // Act - page 2, size 3
        var page2 = _repository.GetAll(2, 3, out int totalCount);

        // Assert
        Assert.Equal(5, totalCount);
        Assert.Equal(2, page2.Count);
    }

    [Fact]
    public void GetByCategory_ReturnsMatchingProducts()
    {
        // Arrange
        var electronics1 = CreateSampleProduct("E-001", "Laptop");
        electronics1.ProductCategory = "Electronics";

        var electronics2 = CreateSampleProduct("E-002", "Phone");
        electronics2.ProductCategory = "Electronics";

        var clothing = CreateSampleProduct("C-001", "Jeans");
        clothing.ProductCategory = "Clothing";

        _context.Products.AddRange(electronics1, electronics2, clothing);
        _context.SaveChanges();

        // Act
        var results = _repository.GetByCategory("Electronics");

        // Assert
        Assert.Equal(2, results.Count);
        Assert.All(results, p => Assert.Equal("Electronics", p.ProductCategory));
    }

    [Fact]
    public void GetByCategory_CaseInsensitive_ReturnsMatchingProducts()
    {
        // Arrange
        var product = CreateSampleProduct("E-CASE-001", "Camera");
        product.ProductCategory = "Electronics";
        _context.Products.Add(product);
        _context.SaveChanges();

        // Act
        var results = _repository.GetByCategory("ELECTRONICS");

        // Assert
        Assert.Single(results);
    }

    [Fact]
    public void Update_ExistingProduct_UpdatesAndReturns()
    {
        // Arrange
        var product = CreateSampleProduct("SKU-UPD-001");
        _context.Products.Add(product);
        _context.SaveChanges();

        // Detach to simulate fresh retrieval
        _context.Entry(product).State = EntityState.Detached;

        var toUpdate = new Product
        {
            ProductId = product.ProductId,
            ProductCategory = "Electronics",
            ProductName = "Updated Product Name",
            Manufacturer = "UpdatedCorp",
            UnitPrice = 149.99m,
            Currency = "EUR",
            Status = "BOOKED",
            StockQuantity = 5,
            Sku = "SKU-UPD-001",
            LastUpdate = DateTime.UtcNow
        };

        // Act
        var result = _repository.Update(toUpdate);

        // Assert
        Assert.Equal("Updated Product Name", result.ProductName);
        Assert.Equal(149.99m, result.UnitPrice);
        Assert.Equal("EUR", result.Currency);
        Assert.Equal("BOOKED", result.Status);
    }

    [Fact]
    public void Delete_ExistingProduct_RemovesProduct()
    {
        // Arrange
        var product = CreateSampleProduct("SKU-DEL-001");
        _context.Products.Add(product);
        _context.SaveChanges();
        var id = product.ProductId;

        // Act
        _repository.Delete(id);

        // Assert
        var deleted = _context.Products.Find(id);
        Assert.Null(deleted);
    }

    [Fact]
    public void Delete_NonExistentProduct_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => _repository.Delete(99999));
    }

    [Fact]
    public void ExistsBySku_ExistingSku_ReturnsTrue()
    {
        // Arrange
        var product = CreateSampleProduct("SKU-EXISTS-001");
        _context.Products.Add(product);
        _context.SaveChanges();

        // Act
        var exists = _repository.ExistsBySku("SKU-EXISTS-001");

        // Assert
        Assert.True(exists);
    }

    [Fact]
    public void ExistsBySku_NonExistentSku_ReturnsFalse()
    {
        // Act
        var exists = _repository.ExistsBySku("SKU-NONEXISTENT");

        // Assert
        Assert.False(exists);
    }

    [Fact]
    public void ExistsBySku_WithExcludeId_ExcludesSelf()
    {
        // Arrange
        var product = CreateSampleProduct("SKU-SELF-001");
        _context.Products.Add(product);
        _context.SaveChanges();

        // Act — same SKU but exclude own ID should return false
        var exists = _repository.ExistsBySku("SKU-SELF-001", product.ProductId);

        // Assert
        Assert.False(exists);
    }

    [Fact]
    public void ExistsById_ExistingId_ReturnsTrue()
    {
        // Arrange
        var product = CreateSampleProduct();
        _context.Products.Add(product);
        _context.SaveChanges();

        // Act
        var exists = _repository.ExistsById(product.ProductId);

        // Assert
        Assert.True(exists);
    }

    [Fact]
    public void ExistsById_NonExistentId_ReturnsFalse()
    {
        // Act
        var exists = _repository.ExistsById(99999);

        // Assert
        Assert.False(exists);
    }
}
