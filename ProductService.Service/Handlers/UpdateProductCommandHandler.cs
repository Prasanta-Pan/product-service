using MediatR;
using ProductService.Service.Commands;
using ProductService.Service.DTOs;
using ProductService.Service.Interfaces;

namespace ProductService.Service.Handlers;

public class UpdateProductCommandHandler(IProductRepository repository) : IRequestHandler<UpdateProductCommand, ProductDto>
{
    public Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var existing = repository.GetById(request.ProductId)
            ?? throw new KeyNotFoundException($"Product with id {request.ProductId} not found.");

        var req = request.Request;

        if (!string.IsNullOrWhiteSpace(req.Sku) && repository.ExistsBySku(req.Sku, request.ProductId))
            throw new InvalidOperationException($"A product with SKU '{req.Sku}' already exists.");

        existing.ProductCategory = req.ProductCategory;
        existing.ProductName = req.ProductName;
        existing.BrandName = req.BrandName;
        existing.Manufacturer = req.Manufacturer;
        existing.ManufactureDate = req.ManufactureDate;
        existing.ProductOrigin = req.ProductOrigin;
        existing.ProductExpiry = req.ProductExpiry;
        existing.UnitPrice = req.UnitPrice;
        existing.Currency = req.Currency;
        existing.Status = req.Status;
        existing.Warranty = req.Warranty;
        existing.LastUpdatedBy = request.UpdatedBy ?? req.LastUpdatedBy;
        existing.StockQuantity = req.StockQuantity;
        existing.Description = req.Description;
        existing.Sku = req.Sku;
        existing.ImageUrl = req.ImageUrl;
        existing.WeightKg = req.WeightKg;

        var saved = repository.Update(existing);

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
