using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderService.Models;
using Xunit;

namespace OrderService.Tests;

/// <summary>
/// End-to-end test that boots the real ASP.NET pipeline (routing, model
/// binding, DI container) in memory, complementing the unit tests above
/// which exercise OrderService in isolation.
/// </summary>
public class OrdersApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrdersApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostOrder_ThenGetById_ReturnsCreatedOrder()
    {
        var request = new CreateOrderRequest
        {
            CustomerName = "Grace Hopper",
            Items = new List<CreateOrderItemRequest>
            {
                new() { ProductName = "Compiler Book", Quantity = 1, UnitPrice = 99.90m }
            }
        };

        var postResponse = await _client.PostAsJsonAsync("/api/orders", request);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var created = await postResponse.Content.ReadFromJsonAsync<Order>();
        Assert.NotNull(created);

        var getResponse = await _client.GetAsync($"/api/orders/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetched = await getResponse.Content.ReadFromJsonAsync<Order>();
        Assert.Equal("Grace Hopper", fetched!.CustomerName);
    }

    [Fact]
    public async Task PostOrder_WithoutItems_ReturnsBadRequest()
    {
        var request = new CreateOrderRequest { CustomerName = "Grace Hopper", Items = new List<CreateOrderItemRequest>() };

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
