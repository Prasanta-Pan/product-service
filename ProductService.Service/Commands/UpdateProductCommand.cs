using MediatR;
using ProductService.Service.DTOs;

namespace ProductService.Service.Commands;

public record UpdateProductCommand(long ProductId, UpdateProductRequest Request, string? UpdatedBy) : IRequest<ProductDto>;
