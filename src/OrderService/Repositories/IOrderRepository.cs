using OrderService.Models;

namespace OrderService.Repositories;

public interface IOrderRepository
{
    Order Add(Order order);
    Order? GetById(int id);
    IEnumerable<Order> GetAll();
    void Update(Order order);
}
