using Lab7.Models;
using System.Collections.Concurrent;

namespace Lab7.Services;

public class ProductService : IProductService
{
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private int _nextId = 1;

    public ProductService()
    {
        var sampleProducts = new List<Product>
        {
            new Product { Id = _nextId++, Name = "Laptop", Price = 999.99m, Category = "Electronics" },
            new Product { Id = _nextId++, Name = "Mouse", Price = 29.99m, Category = "Electronics" },
            new Product { Id = _nextId++, Name = "Keyboard", Price = 79.99m, Category = "Electronics" }
        };

        foreach (var product in sampleProducts)
        {
            _products.TryAdd(product.Id, product);
        }
    }

    public IEnumerable<Product> GetAllProducts()
    {
        return _products.Values.OrderBy(p => p.Id);
    }

    public Product? GetProductById(int id)
    {
        _products.TryGetValue(id, out var product);
        return product;
    }

    public Product CreateProduct(Product product)
    {
        product.Id = Interlocked.Increment(ref _nextId);
        _products.TryAdd(product.Id, product);
        return product;
    }

    public bool UpdateProduct(int id, Product product)
    {
        if (!_products.ContainsKey(id))
        {
            return false;
        }

        product.Id = id;
        _products[id] = product;
        return true;
    }

    public bool DeleteProduct(int id)
    {
        return _products.TryRemove(id, out _);
    }
}
