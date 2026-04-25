using MediatR;
using ProductService.Service.Commands;
using ProductService.Service.DTOs;
using ProductService.Service.Interfaces;

namespace ProductService.Service.Handlers;

public class UpdateProductStatusCommandHandler(IProductRepository repository) : IRequestHandler<UpdateProductStatusCommand, ProductDto>
{
    private static readonly HashSet<string> ValidStatuses = ["AVAILABLE", "SOLD", "BOOKED"];

    public Task<ProductDto> Handle(UpdateProductStatusCommand request, CancellationToken cancellationToken)
    {
        if (!ValidStatuses.Contains(request.Status))
            throw new ArgumentException($"Invalid status '{request.Status}'. Must be one of: AVAILABLE, SOLD, BOOKED.");

        var existing = repository.GetById(request.ProductId)
            ?? throw new KeyNotFoundException($"Product with id {request.ProductId} not found.");

        existing.Status = request.Status;
        existing.LastUpdatedBy = request.UpdatedBy;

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
