namespace OrderService.Models;

/// <summary>Status do ciclo de vida do pedido.</summary>
public enum OrderStatus
{
    /// <summary>Pedido criado, aguardando pagamento.</summary>
    Pending,

    /// <summary>Pedido pago, aguardando envio.</summary>
    Paid,

    /// <summary>Pedido enviado (estado final).</summary>
    Shipped,

    /// <summary>Pedido cancelado antes do envio.</summary>
    Cancelled
}

/// <summary>Representa um pedido e seus itens.</summary>
public class Order
{
    /// <summary>Identificador do pedido.</summary>
    public int Id { get; set; }

    /// <summary>Nome do cliente.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Itens do pedido.</summary>
    public List<OrderItem> Items { get; set; } = new();

    /// <summary>Status atual do pedido.</summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>Valor total do pedido (soma de quantidade × preço unitário de cada item).</summary>
    public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
}

/// <summary>Item de um pedido.</summary>
public class OrderItem
{
    /// <summary>Nome do produto.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Quantidade do item.</summary>
    public int Quantity { get; set; }

    /// <summary>Preço unitário do item.</summary>
    public decimal UnitPrice { get; set; }
}
