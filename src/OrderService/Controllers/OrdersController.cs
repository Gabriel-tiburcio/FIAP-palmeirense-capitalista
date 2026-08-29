using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers;

/// <summary>
/// Gerencia pedidos: criação, consulta e transições de status
/// (Pending → Paid → Shipped, ou Cancelled antes do envio).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Cria um novo pedido.</summary>
    /// <param name="request">Cliente e itens do pedido.</param>
    /// <response code="201">Pedido criado com sucesso.</response>
    /// <response code="400">Requisição inválida (cliente ou itens ausentes/incorretos).</response>
    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Order> Create(CreateOrderRequest request)
    {
        try
        {
            var order = _orderService.CreateOrder(request);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (InvalidOrderStateException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>Lista todos os pedidos.</summary>
    /// <response code="200">Lista de pedidos retornada com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Order>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Order>> GetAll() => Ok(_orderService.GetAllOrders());

    /// <summary>Busca um pedido pelo id.</summary>
    /// <param name="id">Identificador do pedido.</param>
    /// <response code="200">Pedido encontrado.</response>
    /// <response code="404">Pedido não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Order> GetById(int id)
    {
        var order = _orderService.GetOrder(id);
        return order is null ? NotFound() : Ok(order);
    }

    /// <summary>Marca o pedido como pago (Pending → Paid).</summary>
    /// <param name="id">Identificador do pedido.</param>
    /// <response code="200">Pedido pago com sucesso.</response>
    /// <response code="404">Pedido não encontrado.</response>
    /// <response code="409">Transição de status inválida para o estado atual.</response>
    [HttpPost("{id:int}/pay")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Order> Pay(int id) => Transition(() => _orderService.PayOrder(id));

    /// <summary>Marca o pedido como enviado (Paid → Shipped).</summary>
    /// <param name="id">Identificador do pedido.</param>
    /// <response code="200">Pedido enviado com sucesso.</response>
    /// <response code="404">Pedido não encontrado.</response>
    /// <response code="409">Transição de status inválida para o estado atual.</response>
    [HttpPost("{id:int}/ship")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Order> Ship(int id) => Transition(() => _orderService.ShipOrder(id));

    /// <summary>Cancela o pedido, desde que ainda não tenha sido enviado.</summary>
    /// <param name="id">Identificador do pedido.</param>
    /// <response code="200">Pedido cancelado com sucesso.</response>
    /// <response code="404">Pedido não encontrado.</response>
    /// <response code="409">Pedido já enviado, não pode ser cancelado.</response>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Order> Cancel(int id) => Transition(() => _orderService.CancelOrder(id));

    private ActionResult<Order> Transition(Func<Order> action)
    {
        try
        {
            return Ok(action());
        }
        catch (OrderNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOrderStateException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
