using OrderService.Models;

namespace OrderService.Services;

public class OrderStore
{
    private readonly List<Order> _orders = new();
    private int _nextId = 1;

    public Order Add(Order order)
    {
        order.Id = _nextId++;
        order.CreatedAt = DateTime.UtcNow;

        _orders.Add(order);

        return order;
    }

    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(o => o.Id == id);
    }

    public List<Order> GetByCustomerId(int customerId)
    {
        return _orders
            .Where(o => o.CustomerId == customerId)
            .ToList();
    }
}