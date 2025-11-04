using Lab7.Models;

namespace Lab7.Services;

public interface IOrderService
{
    IEnumerable<Order> GetAllOrders();
    Order? GetOrderById(int id);
    (Order? order, string? errorMessage) CreateOrder(Order order, IProductService productService);
}
