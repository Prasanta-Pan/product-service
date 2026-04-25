using MediatR;
using ProductService.Service.DTOs;
using ProductService.Service.Interfaces;
using ProductService.Service.Queries;

namespace ProductService.Service.Handlers;

public class GetProductByIdQueryHandler(IProductRepository repository) : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    public Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = repository.GetById(request.ProductId);
        if (product is null)
            return Task.FromResult<ProductDto?>(null);

        var dto = new ProductDto
        {
            ProductId = product.ProductId,
            ProductCategory = product.ProductCategory,
            ProductName = product.ProductName,
            BrandName = product.BrandName,
            Manufacturer = product.Manufacturer,
            ManufactureDate = product.ManufactureDate,
            ProductOrigin = product.ProductOrigin,
            ProductExpiry = product.ProductExpiry,
            UnitPrice = product.UnitPrice,
            Currency = product.Currency,
            Status = product.Status,
            Warranty = product.Warranty,
            LastUpdate = product.LastUpdate,
            LastUpdatedBy = product.LastUpdatedBy,
            StockQuantity = product.StockQuantity,
            Description = product.Description,
            Sku = product.Sku,
            ImageUrl = product.ImageUrl,
            WeightKg = product.WeightKg
        };

        return Task.FromResult<ProductDto?>(dto);
    }
}
