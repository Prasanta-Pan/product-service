using MediatR;

namespace ProductService.Service.Commands;

public record DeleteProductCommand(long ProductId) : IRequest<bool>;
