namespace API.DTOs;

public record OrderItemRequest(Guid ProductId, int Quantity);

public record CreateOrderRequest(
    string CustomerEmail,
    List<OrderItemRequest> Items
);