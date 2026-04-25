using MediatR;
using ProductService.Data.Entities;
using ProductService.Service.Commands;
using ProductService.Service.DTOs;
using ProductService.Service.Interfaces;

namespace ProductService.Service.Handlers;

public class CreateProductCommandHandler(IProductRepository repository) : IRequestHandler<CreateProductCommand, ProductDto>
{
    public Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var req = request.Request;

        if (!string.IsNullOrWhiteSpace(req.Sku) && repository.ExistsBySku(req.Sku))
            throw new InvalidOperationException($"A product with SKU '{req.Sku}' already exists.");

        var product = new Product
        {
            ProductCategory = req.ProductCategory,
            ProductName = req.ProductName,
            BrandName = req.BrandName,
            Manufacturer = req.Manufacturer,
            ManufactureDate = req.ManufactureDate,
            ProductOrigin = req.ProductOrigin,
            ProductExpiry = req.ProductExpiry,
            UnitPrice = req.UnitPrice,
            Currency = req.Currency,
            Status = req.Status,
            Warranty = req.Warranty,
            LastUpdatedBy = request.CreatedBy ?? req.LastUpdatedBy,
            StockQuantity = req.StockQuantity,
            Description = req.Description,
            Sku = req.Sku,
            ImageUrl = req.ImageUrl,
            WeightKg = req.WeightKg,
            LastUpdate = DateTime.UtcNow
        };

        var saved = repository.Add(product);

        var dto = new ProductDto
        {
            ProductId = saved.ProductId,
            ProductCategory = saved.ProductCategory,
            ProductName = saved.ProductName,
            BrandName = saved.BrandName,
            Manufacturer = saved.Manufacturer,
            ManufactureDate = saved.ManufactureDate,
            ProductOrigin = saved.ProductOrigin,
            ProductExpiry = saved.ProductExpiry,
            UnitPrice = saved.UnitPrice,
            Currency = saved.Currency,
            Status = saved.Status,
            Warranty = saved.Warranty,
            LastUpdate = saved.LastUpdate,
            LastUpdatedBy = saved.LastUpdatedBy,
            StockQuantity = saved.StockQuantity,
            Description = saved.Description,
            Sku = saved.Sku,
            ImageUrl = saved.ImageUrl,
            WeightKg = saved.WeightKg
        };

        return Task.FromResult(dto);
    }
}
