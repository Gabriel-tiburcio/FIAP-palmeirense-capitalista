using System.Collections.Concurrent;
using OrderService.Models;

namespace OrderService.Repositories;

/// <summary>
/// Simple in-memory store. Good enough for the assignment; a real deployment
/// would swap this for an EF Core / database-backed repository behind the
/// same IOrderRepository contract (Dependency Inversion in practice).
/// </summary>
public class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<int, Order> _orders = new();
    private int _nextId = 1;

    public Order Add(Order order)
    {
        order.Id = Interlocked.Increment(ref _nextId) - 1;
        _orders[order.Id] = order;
        return order;
    }

    public Order? GetById(int id) => _orders.GetValueOrDefault(id);

    public IEnumerable<Order> GetAll() => _orders.Values.OrderBy(o => o.Id);

    public void Update(Order order) => _orders[order.Id] = order;
}
