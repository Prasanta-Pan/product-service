using MediatR;
using ProductService.Service.DTOs;

namespace ProductService.Service.Queries;

public record GetProductsByCategoryQuery(string Category) : IRequest<IReadOnlyList<ProductDto>>;
