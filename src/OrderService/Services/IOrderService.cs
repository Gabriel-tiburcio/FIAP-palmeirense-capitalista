using OrderService.Models;

namespace OrderService.Services;

public interface IOrderService
{
    Order CreateOrder(CreateOrderRequest request);
    Order? GetOrder(int id);
    IEnumerable<Order> GetAllOrders();
    Order PayOrder(int id);
    Order ShipOrder(int id);
    Order CancelOrder(int id);
}
