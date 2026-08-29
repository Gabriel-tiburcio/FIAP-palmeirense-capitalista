namespace OrderService.Models;

/// <summary>Item informado na criação de um pedido.</summary>
public class CreateOrderItemRequest
{
    /// <summary>Nome do produto.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Quantidade do item (deve ser maior que zero).</summary>
    public int Quantity { get; set; }

    /// <summary>Preço unitário do item (não pode ser negativo).</summary>
    public decimal UnitPrice { get; set; }
}

/// <summary>Corpo da requisição para criação de um pedido.</summary>
public class CreateOrderRequest
{
    /// <summary>Nome do cliente (obrigatório).</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Itens do pedido (ao menos um item é obrigatório).</summary>
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}
