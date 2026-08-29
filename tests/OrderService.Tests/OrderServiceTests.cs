using OrderService.Models;
using OrderService.Repositories;
using OrderService.Services;
using Xunit;

namespace OrderService.Tests;

public class OrderServiceTests
{
    private static IOrderService BuildService() => new OrderService.Services.OrderService(new InMemoryOrderRepository());

    private static CreateOrderRequest ValidRequest() => new()
    {
        CustomerName = "Ada Lovelace",
        Items = new List<CreateOrderItemRequest>
        {
            new() { ProductName = "Keyboard", Quantity = 2, UnitPrice = 150m },
            new() { ProductName = "Mouse", Quantity = 1, UnitPrice = 80m }
        }
    };

    [Fact]
    public void CreateOrder_WithValidItems_ComputesTotalAndStartsPending()
    {
        var service = BuildService();

        var order = service.CreateOrder(ValidRequest());

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(380m, order.Total); // (2 * 150) + (1 * 80)
        Assert.True(order.Id > 0);
    }

    [Fact]
    public void CreateOrder_WithNoItems_ThrowsInvalidOrderState()
    {
        var service = BuildService();
        var request = new CreateOrderRequest { CustomerName = "Ada Lovelace", Items = new List<CreateOrderItemRequest>() };

        Assert.Throws<InvalidOrderStateException>(() => service.CreateOrder(request));
    }

    [Fact]
    public void PayOrder_ThenShip_MovesThroughLifecycleInOrder()
    {
        var service = BuildService();
        var order = service.CreateOrder(ValidRequest());

        service.PayOrder(order.Id);
        var shipped = service.ShipOrder(order.Id);

        Assert.Equal(OrderStatus.Shipped, shipped.Status);
    }

    [Fact]
    public void ShipOrder_WithoutPaymentFirst_ThrowsInvalidOrderState()
    {
        var service = BuildService();
        var order = service.CreateOrder(ValidRequest());

        Assert.Throws<InvalidOrderStateException>(() => service.ShipOrder(order.Id));
    }

    [Fact]
    public void CancelOrder_AfterShipping_ThrowsInvalidOrderState()
    {
        var service = BuildService();
        var order = service.CreateOrder(ValidRequest());
        service.PayOrder(order.Id);
        service.ShipOrder(order.Id);

        Assert.Throws<InvalidOrderStateException>(() => service.CancelOrder(order.Id));
    }

    [Fact]
    public void PayOrder_ForUnknownId_ThrowsOrderNotFound()
    {
        var service = BuildService();

        Assert.Throws<OrderNotFoundException>(() => service.PayOrder(999));
    }
}
