using Microsoft.EntityFrameworkCore;
using ProductService.Data.Context;
using ProductService.Data.Entities;
using ProductService.Service.Interfaces;

namespace ProductService.Data.Repositories;

public class ProductRepository(ProductDbContext context) : IProductRepository
{
    public Product? GetById(long id)
    {
        return context.Products
                      .AsNoTracking()
                      .FirstOrDefault(p => p.ProductId == id);
    }

    public IReadOnlyList<Product> GetAll(int pageNumber, int pageSize, out int totalCount)
    {
        totalCount = context.Products.Count();

        var items = context.Products
                           .AsNoTracking()
                           .OrderBy(p => p.ProductId)
                           .Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize)
                           .ToList();

        return items;
    }

    public IReadOnlyList<Product> GetByCategory(string category)
    {
        return context.Products
                      .AsNoTracking()
                      .Where(p => p.ProductCategory.ToLower() == category.ToLower())
                      .OrderBy(p => p.ProductId)
                      .ToList();
    }

    public Product Add(Product product)
    {
        product.LastUpdate = DateTime.UtcNow;
        context.Products.Add(product);
        context.SaveChanges();
        return product;
    }

    public Product Update(Product product)
    {
        product.LastUpdate = DateTime.UtcNow;
        context.Products.Update(product);
        context.SaveChanges();
        return product;
    }

    public void Delete(long id)
    {
        var product = context.Products.Find(id);
        if (product is null)
            throw new KeyNotFoundException($"Product with id {id} not found.");

        context.Products.Remove(product);
        context.SaveChanges();
    }

    public bool ExistsBySku(string sku, long? excludeId = null)
    {
        return context.Products.Any(p =>
            p.Sku == sku && (excludeId == null || p.ProductId != excludeId.Value));
    }

    public bool ExistsById(long id)
    {
        return context.Products.Any(p => p.ProductId == id);
    }
}
