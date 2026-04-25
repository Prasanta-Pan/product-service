using MediatR;
using ProductService.Service.DTOs;
using ProductService.Service.Interfaces;
using ProductService.Service.Queries;

namespace ProductService.Service.Handlers;

public class GetAllProductsQueryHandler(IProductRepository repository) : IRequestHandler<GetAllProductsQuery, PagedResult<ProductDto>>
{
    public Task<PagedResult<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        int pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        int pageSize = request.PageSize < 1 ? 20 : (request.PageSize > 100 ? 100 : request.PageSize);

        var products = repository.GetAll(pageNumber, pageSize, out int totalCount);

        var dtos = products.Select(p => new ProductDto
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

        var result = PagedResult<ProductDto>.Create(dtos, pageNumber, pageSize, totalCount);
        return Task.FromResult(result);
    }
}
