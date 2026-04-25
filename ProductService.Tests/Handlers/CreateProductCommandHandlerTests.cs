using Moq;
using ProductService.Data.Entities;
using ProductService.Service.Commands;
using ProductService.Service.DTOs;
using ProductService.Service.Handlers;
using ProductService.Service.Interfaces;
using Xunit;

namespace ProductService.Tests.Handlers;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _handler = new CreateProductCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public void Handle_WithValidRequest_CreatesAndReturnsProductDto()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            ProductCategory = "Electronics",
            ProductName = "Wireless Mouse",
            BrandName = "TechBrand",
            Manufacturer = "TechCorp",
            UnitPrice = 49.99m,
            Currency = "USD",
            Status = "AVAILABLE",
            StockQuantity = 100,
            Sku = "MOUSE-001",
            Description = "Ergonomic wireless mouse"
        };

        _repositoryMock
            .Setup(r => r.ExistsBySku("MOUSE-001", null))
            .Returns(false);

        _repositoryMock
            .Setup(r => r.Add(It.IsAny<Product>()))
            .Returns((Product p) =>
            {
                p.ProductId = 10;
                return p;
            });

        var command = new CreateProductCommand(request, "admin@example.com");

        // Act
        var result = _handler.Handle(command, CancellationToken.None).GetAwaiter().GetResult();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.ProductId);
        Assert.Equal("Electronics", result.ProductCategory);
        Assert.Equal("Wireless Mouse", result.ProductName);
        Assert.Equal("TechBrand", result.BrandName);
        Assert.Equal("TechCorp", result.Manufacturer);
        Assert.Equal(49.99m, result.UnitPrice);
        Assert.Equal("USD", result.Currency);
        Assert.Equal("AVAILABLE", result.Status);
        Assert.Equal(100, result.StockQuantity);
        Assert.Equal("MOUSE-001", result.Sku);
        Assert.Equal("admin@example.com", result.LastUpdatedBy);

        _repositoryMock.Verify(r => r.ExistsBySku("MOUSE-001", null), Times.Once);
        _repositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public void Handle_WithDuplicateSku_ThrowsInvalidOperationException()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            ProductCategory = "Electronics",
            ProductName = "Keyboard Pro",
            BrandName = "TechBrand",
            Manufacturer = "TechCorp",
            UnitPrice = 89.99m,
            Currency = "USD",
            Status = "AVAILABLE",
            StockQuantity = 50,
            Sku = "KB-DUPLICATE-001"
        };

        _repositoryMock
            .Setup(r => r.ExistsBySku("KB-DUPLICATE-001", null))
            .Returns(true);

        var command = new CreateProductCommand(request, "admin@example.com");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            _handler.Handle(command, CancellationToken.None).GetAwaiter().GetResult());

        Assert.Contains("KB-DUPLICATE-001", ex.Message);
        Assert.Contains("already exists", ex.Message);

        _repositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public void Handle_WithNullSku_SkipsSkuCheck()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            ProductCategory = "Clothing",
            ProductName = "Blue Jeans",
            Manufacturer = "FashionCo",
            UnitPrice = 59.99m,
            Sku = null
        };

        _repositoryMock
            .Setup(r => r.Add(It.IsAny<Product>()))
            .Returns((Product p) =>
            {
                p.ProductId = 20;
                return p;
            });

        var command = new CreateProductCommand(request, "manager@example.com");

        // Act
        var result = _handler.Handle(command, CancellationToken.None).GetAwaiter().GetResult();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(20, result.ProductId);
        Assert.Null(result.Sku);

        // ExistsBySku should never be called for null SKU
        _repositoryMock.Verify(r => r.ExistsBySku(It.IsAny<string>(), It.IsAny<long?>()), Times.Never);
        _repositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public void Handle_CreatedByFromCommandTakesPrecedence()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            ProductCategory = "Books",
            ProductName = "Clean Code",
            Manufacturer = "Pearson",
            UnitPrice = 39.99m,
            LastUpdatedBy = "requestUser@example.com"
        };

        _repositoryMock
            .Setup(r => r.Add(It.IsAny<Product>()))
            .Returns((Product p) =>
            {
                p.ProductId = 30;
                return p;
            });

        var command = new CreateProductCommand(request, "commandUser@example.com");

        // Act
        var result = _handler.Handle(command, CancellationToken.None).GetAwaiter().GetResult();

        // Assert
        Assert.Equal("commandUser@example.com", result.LastUpdatedBy);
    }
}
