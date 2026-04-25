using MediatR;
using ProductService.Service.DTOs;

namespace ProductService.Service.Commands;

public record UpdateProductStatusCommand(long ProductId, string Status, string? UpdatedBy) : IRequest<ProductDto>;
