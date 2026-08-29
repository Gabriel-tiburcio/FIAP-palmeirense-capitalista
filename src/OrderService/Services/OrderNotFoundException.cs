namespace OrderService.Services;

public class OrderNotFoundException(int id) : Exception($"Order {id} was not found.");

public class InvalidOrderStateException(string message) : Exception(message);
