using ProductService.Data.Entities;

namespace ProductService.Service.Interfaces;

public interface IProductRepository
{
    Product? GetById(long id);
    IReadOnlyList<Product> GetAll(int pageNumber, int pageSize, out int totalCount);
    IReadOnlyList<Product> GetByCategory(string category);
    Product Add(Product product);
    Product Update(Product product);
    void Delete(long id);
    bool ExistsBySku(string sku, long? excludeId = null);
    bool ExistsById(long id);
}
