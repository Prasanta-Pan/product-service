using Moq;
using ProductService.Data.Entities;
using ProductService.Service.Handlers;
using ProductService.Service.Interfaces;
using ProductService.Service.Queries;
using Xunit;

namespace ProductService.Tests.Handlers;

public class GetProductByIdQueryHandlerTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly GetProductByIdQueryHandler _handler;

    public GetProductByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _handler = new GetProductByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public void Handle_WhenProductExists_ReturnsProductDto()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductCategory = "Electronics",
            ProductName = "Laptop Pro 15",
            BrandName = "TechBrand",
            Manufacturer = "TechCorp",
            UnitPrice = 1299.99m,
            Currency = "USD",
            Status = "AVAILABLE",
            StockQuantity = 10,
            Sku = "LAPTOP-001",
            LastUpdate = DateTime.UtcNow
        };

        _repositoryMock
            .Setup(r => r.GetById(1))
            .Returns(product);

        var query = new GetProductByIdQuery(1);

        // Act
        var result = _handler.Handle(query, CancellationToken.None).GetAwaiter().GetResult();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        Assert.Equal("Electronics", result.ProductCategory);
        Assert.Equal("Laptop Pro 15", result.ProductName);
        Assert.Equal("TechBrand", result.BrandName);
        Assert.Equal("TechCorp", result.Manufacturer);
        Assert.Equal(1299.99m, result.UnitPrice);
        Assert.Equal("USD", result.Currency);
        Assert.Equal("AVAILABLE", result.Status);
        Assert.Equal(10, result.StockQuantity);
        Assert.Equal("LAPTOP-001", result.Sku);

        _repositoryMock.Verify(r => r.GetById(1), Times.Once);
    }

    [Fact]
    public void Handle_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetById(999))
            .Returns((Product?)null);

        var query = new GetProductByIdQuery(999);

        // Act
        var result = _handler.Handle(query, CancellationToken.None).GetAwaiter().GetResult();

        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(r => r.GetById(999), Times.Once);
    }

    [Fact]
    public void Handle_MapsAllFieldsCorrectly()
    {
        // Arrange
        var manufactureDate = new DateOnly(2023, 1, 15);
        var expiryDate = new DateOnly(2025, 12, 31);
        var warrantyDate = new DateOnly(2025, 1, 15);
        var lastUpdate = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc);

        var product = new Product
        {
            ProductId = 42,
            ProductCategory = "Food",
            ProductName = "Organic Honey",
            BrandName = "NatureFarm",
            Manufacturer = "BeeKeepers Inc.",
            ManufactureDate = manufactureDate,
            ProductOrigin = "New Zealand",
            ProductExpiry = expiryDate,
            UnitPrice = 24.99m,
            Currency = "USD",
            Status = "AVAILABLE",
            Warranty = warrantyDate,
            LastUpdate = lastUpdate,
            LastUpdatedBy = "admin@example.com",
            StockQuantity = 50,
            Description = "Raw organic honey",
            Sku = "HONEY-NZ-001",
            ImageUrl = "https://example.com/honey.jpg",
            WeightKg = 0.5m
        };

        _repositoryMock.Setup(r => r.GetById(42)).Returns(product);

        var query = new GetProductByIdQuery(42);

        // Act
        var result = _handler.Handle(query, CancellationToken.None).GetAwaiter().GetResult();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(42, result.ProductId);
        Assert.Equal("Food", result.ProductCategory);
        Assert.Equal("Organic Honey", result.ProductName);
        Assert.Equal("NatureFarm", result.BrandName);
        Assert.Equal("BeeKeepers Inc.", result.Manufacturer);
        Assert.Equal(manufactureDate, result.ManufactureDate);
        Assert.Equal("New Zealand", result.ProductOrigin);
        Assert.Equal(expiryDate, result.ProductExpiry);
        Assert.Equal(24.99m, result.UnitPrice);
        Assert.Equal("USD", result.Currency);
        Assert.Equal("AVAILABLE", result.Status);
        Assert.Equal(warrantyDate, result.Warranty);
        Assert.Equal(lastUpdate, result.LastUpdate);
        Assert.Equal("admin@example.com", result.LastUpdatedBy);
        Assert.Equal(50, result.StockQuantity);
        Assert.Equal("Raw organic honey", result.Description);
        Assert.Equal("HONEY-NZ-001", result.Sku);
        Assert.Equal("https://example.com/honey.jpg", result.ImageUrl);
        Assert.Equal(0.5m, result.WeightKg);
    }
}
