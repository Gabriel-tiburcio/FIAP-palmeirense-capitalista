# Order Service — Avaliação Final (Engineering Software Development)

Microsserviço de gerenciamento de pedidos (Order Management API) construído em
**C# / ASP.NET Core (.NET 10)**, com sua respectiva suíte de testes automatizados
(**xUnit**), atendendo ao **Caminho 2** do enunciado: *"Construir o Test Suite
para o microsserviço (com ao menos 3 testes)."*

## O que foi feito

O `OrderService` expõe uma API REST para criar pedidos e movê-los pelo ciclo de
vida `Pending → Paid → Shipped`, com a possibilidade de `Cancelled` antes do
envio. A regra de negócio (transições de estado, validação de itens, cálculo
do total) fica isolada em `Services/OrderService.cs`, separada da persistência
(`Repositories/InMemoryOrderRepository.cs`, um repositório em memória atrás da
interface `IOrderRepository`) e da camada HTTP (`Controllers/OrdersController.cs`).
Essa separação existe justamente para que a suíte de testes consiga validar as
regras de negócio sem precisar subir um banco de dados ou depender do pipeline
HTTP inteiro.

A suíte de testes (`tests/OrderService.Tests`) cobre dois níveis:

- **Testes unitários** (`OrderServiceTests.cs`, 6 testes) exercitam o serviço
  diretamente: criação de pedido válido e cálculo do total, rejeição de pedido
  sem itens, transições de status válidas e inválidas (pagar → enviar,
  cancelar depois de enviado, etc.), e erro ao operar um pedido inexistente.
- **Testes de integração** (`OrdersApiTests.cs`, 2 testes) sobem a aplicação
  real em memória via `WebApplicationFactory<Program>` e validam o
  comportamento fim a fim pela API HTTP (criar e buscar um pedido; rejeitar
  criação sem itens com `400 Bad Request`).

No total: **8 testes automatizados**, todos passando (`dotnet test`).

## Como rodar

```bash
# Rodar a API
dotnet run --project src/OrderService

# Rodar a suíte de testes
dotnet test
```

A API expõe, entre outras, as rotas:

- `POST /api/orders` — cria um pedido
- `GET /api/orders` / `GET /api/orders/{id}` — consulta pedidos
- `POST /api/orders/{id}/pay`, `/ship`, `/cancel` — transições de status

Com a aplicação rodando em modo de desenvolvimento, a documentação interativa
(Swagger UI) fica disponível em `http://localhost:<porta>/swagger`. Veja
também [docs/API.md](docs/API.md) para a documentação detalhada dos
endpoints.

## Estrutura do projeto

```
AvaliacaoFinal/
├── src/OrderService/            # microsserviço (API)
│   ├── Controllers/
│   ├── Models/
│   ├── Repositories/
│   └── Services/
└── tests/OrderService.Tests/    # suíte de testes (xUnit)
```
