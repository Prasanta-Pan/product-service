using MediatR;
using ProductService.Service.DTOs;

namespace ProductService.Service.Commands;

public record CreateProductCommand(CreateProductRequest Request, string? CreatedBy) : IRequest<ProductDto>;
