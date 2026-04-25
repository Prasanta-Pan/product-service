using MediatR;
using ProductService.Service.Commands;
using ProductService.Service.Interfaces;

namespace ProductService.Service.Handlers;

public class DeleteProductCommandHandler(IProductRepository repository) : IRequestHandler<DeleteProductCommand, bool>
{
    public Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        if (!repository.ExistsById(request.ProductId))
            throw new KeyNotFoundException($"Product with id {request.ProductId} not found.");

        repository.Delete(request.ProductId);
        return Task.FromResult(true);
    }
}
