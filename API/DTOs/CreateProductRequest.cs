namespace API.DTOs;

public record CreateProductRequest(
    string Name,
    string Sku,
    decimal Price,
    int StockQuantity
);