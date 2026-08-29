# API — Order Service

Documentação rápida dos endpoints REST expostos pelo `OrderService`.

## Swagger

Com a aplicação rodando em ambiente de desenvolvimento, a documentação
interativa (Swagger UI) fica disponível em:

```
http://localhost:<porta>/swagger
```

O documento OpenAPI (JSON) usado pelo Swagger UI é gerado automaticamente
pelo ASP.NET Core e pode ser consultado diretamente em:

```
http://localhost:<porta>/openapi/v1.json
```

## Endpoints

| Método | Rota                       | Descrição                                   |
|--------|----------------------------|----------------------------------------------|
| POST   | `/api/orders`               | Cria um novo pedido                          |
| GET    | `/api/orders`                | Lista todos os pedidos                       |
| GET    | `/api/orders/{id}`           | Busca um pedido pelo id                      |
| POST   | `/api/orders/{id}/pay`       | Marca o pedido como pago (Pending → Paid)    |
| POST   | `/api/orders/{id}/ship`      | Marca o pedido como enviado (Paid → Shipped) |
| POST   | `/api/orders/{id}/cancel`    | Cancela o pedido (se ainda não foi enviado)  |

### Ciclo de vida do pedido

```
Pending --pay--> Paid --ship--> Shipped
   |
   +--cancel--> Cancelled   (Paid também pode ser cancelado)
```

### `POST /api/orders`

Cria um pedido. Requer `customerName` e ao menos um item em `items`.

**Request body**
```json
{
  "customerName": "Maria Silva",
  "items": [
    { "productName": "Teclado", "quantity": 1, "unitPrice": 250.00 }
  ]
}
```

**Respostas**
- `201 Created` — pedido criado, retorna o `Order` completo.
- `400 Bad Request` — `customerName` vazio, `items` vazio, ou item com
  `quantity <= 0` / `unitPrice < 0`.

### `GET /api/orders`

Retorna a lista de todos os pedidos (`200 OK`).

### `GET /api/orders/{id}`

- `200 OK` — pedido encontrado.
- `404 Not Found` — pedido inexistente.

### `POST /api/orders/{id}/pay`, `/ship`, `/cancel`

Transições de status.

- `200 OK` — transição aplicada, retorna o `Order` atualizado.
- `404 Not Found` — pedido inexistente.
- `409 Conflict` — transição inválida para o status atual (ex.: enviar um
  pedido que ainda não foi pago, ou cancelar um pedido já enviado).

## Modelo `Order`

| Campo          | Tipo                                  |
|----------------|----------------------------------------|
| `id`           | `int`                                  |
| `customerName` | `string`                               |
| `items`        | `OrderItem[]` (`productName`, `quantity`, `unitPrice`) |
| `status`       | `Pending` \| `Paid` \| `Shipped` \| `Cancelled` |
| `total`        | `decimal` (calculado: soma de `quantity * unitPrice`) |
