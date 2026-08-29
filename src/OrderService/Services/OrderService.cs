using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Services;

/// <summary>
/// Holds the order lifecycle rules (Pending -> Paid -> Shipped, or Cancelled
/// before shipping). Kept separate from the repository (persistence) and the
/// controller (HTTP concerns) so each class has a single reason to change.
/// </summary>
public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public Order CreateOrder(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
            throw new InvalidOrderStateException("CustomerName is required.");

        if (request.Items is null || request.Items.Count == 0)
            throw new InvalidOrderStateException("An order must have at least one item.");

        if (request.Items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0))
            throw new InvalidOrderStateException("Item quantity must be positive and unit price cannot be negative.");

        var order = new Order
        {
            CustomerName = request.CustomerName,
            Items = request.Items
                .Select(i => new OrderItem { ProductName = i.ProductName, Quantity = i.Quantity, UnitPrice = i.UnitPrice })
                .ToList(),
            Status = OrderStatus.Pending
        };

        return _repository.Add(order);
    }

    public Order? GetOrder(int id) => _repository.GetById(id);

    public IEnumerable<Order> GetAllOrders() => _repository.GetAll();

    public Order PayOrder(int id)
    {
        var order = GetExistingOrder(id);

        if (order.Status != OrderStatus.Pending)
            throw new InvalidOrderStateException($"Order {id} cannot be paid from status {order.Status}.");

        order.Status = OrderStatus.Paid;
        _repository.Update(order);
        return order;
    }

    public Order ShipOrder(int id)
    {
        var order = GetExistingOrder(id);

        if (order.Status != OrderStatus.Paid)
            throw new InvalidOrderStateException($"Order {id} cannot be shipped from status {order.Status}.");

        order.Status = OrderStatus.Shipped;
        _repository.Update(order);
        return order;
    }

    public Order CancelOrder(int id)
    {
        var order = GetExistingOrder(id);

        if (order.Status == OrderStatus.Shipped)
            throw new InvalidOrderStateException($"Order {id} has already shipped and cannot be cancelled.");

        order.Status = OrderStatus.Cancelled;
        _repository.Update(order);
        return order;
    }

    private Order GetExistingOrder(int id) => _repository.GetById(id) ?? throw new OrderNotFoundException(id);
}
