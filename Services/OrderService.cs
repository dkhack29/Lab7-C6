using Lab7.Models;
using System.Collections.Concurrent;

namespace Lab7.Services;

public class OrderService : IOrderService
{
    private readonly ConcurrentDictionary<int, Order> _orders = new();
    private int _nextOrderId = 1;
    private int _nextOrderItemId = 1;

    public OrderService()
    {
    }

    public IEnumerable<Order> GetAllOrders()
    {
        return _orders.Values.OrderBy(o => o.Id).ToList();
    }

    public Order? GetOrderById(int id)
    {
        _orders.TryGetValue(id, out var order);
        return order;
    }

    public (Order? order, string? errorMessage) CreateOrder(Order order, IProductService productService)
    {
        if (order.Items == null || order.Items.Count == 0)
        {
            return (null, "Order must contain at least one item.");
        }

        foreach (var item in order.Items)
        {
            if (item.Quantity <= 0)
            {
                return (null, $"Quantity must be greater than 0 for product ID {item.ProductId}.");
            }

            var product = productService.GetProductById(item.ProductId);
            if (product == null)
            {
                return (null, $"Product with ID {item.ProductId} does not exist.");
            }
        }

        var newOrder = new Order
        {
            Id = Interlocked.Increment(ref _nextOrderId),
            CustomerName = order.CustomerName,
            OrderDate = DateTime.UtcNow,
            Items = new List<OrderItem>()
        };

        foreach (var item in order.Items)
        {
            newOrder.Items.Add(new OrderItem
            {
                Id = Interlocked.Increment(ref _nextOrderItemId),
                ProductId = item.ProductId,
                Quantity = item.Quantity
            });
        }

        _orders.TryAdd(newOrder.Id, newOrder);
        return (newOrder, null);
    }
}
