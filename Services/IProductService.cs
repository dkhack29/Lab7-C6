using Lab7.Models;

namespace Lab7.Services;

public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    Product? GetProductById(int id);
    Product CreateProduct(Product product);
    bool UpdateProduct(int id, Product product);
    bool DeleteProduct(int id);
}
