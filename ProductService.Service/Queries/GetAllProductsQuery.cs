using MediatR;
using ProductService.Service.DTOs;

namespace ProductService.Service.Queries;

public record GetAllProductsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<PagedResult<ProductDto>>;
