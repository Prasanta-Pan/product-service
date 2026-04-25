using MediatR;
using ProductService.Service.DTOs;

namespace ProductService.Service.Queries;

public record GetProductByIdQuery(long ProductId) : IRequest<ProductDto?>;
