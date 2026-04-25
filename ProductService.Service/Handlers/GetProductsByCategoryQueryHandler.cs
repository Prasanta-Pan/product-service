using MediatR;
using ProductService.Service.DTOs;
using ProductService.Service.Interfaces;
using ProductService.Service.Queries;

namespace ProductService.Service.Handlers;

public class GetProductsByCategoryQueryHandler(IProductRepository repository) : IRequestHandler<GetProductsByCategoryQuery, IReadOnlyList<ProductDto>>
{
    public Task<IReadOnlyList<ProductDto>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var products = repository.GetByCategory(request.Category);

        IReadOnlyList<ProductDto> dtos = products.Select(p => new ProductDto
        {
            ProductId = p.ProductId,
            ProductCategory = p.ProductCategory,
            ProductName = p.ProductName,
            BrandName = p.BrandName,
            Manufacturer = p.Manufacturer,
            ManufactureDate = p.ManufactureDate,
            ProductOrigin = p.ProductOrigin,
            ProductExpiry = p.ProductExpiry,
            UnitPrice = p.UnitPrice,
            Currency = p.Currency,
            Status = p.Status,
            Warranty = p.Warranty,
            LastUpdate = p.LastUpdate,
            LastUpdatedBy = p.LastUpdatedBy,
            StockQuantity = p.StockQuantity,
            Description = p.Description,
            Sku = p.Sku,
            ImageUrl = p.ImageUrl,
            WeightKg = p.WeightKg
        }).ToList();

        return Task.FromResult(dtos);
    }
}
