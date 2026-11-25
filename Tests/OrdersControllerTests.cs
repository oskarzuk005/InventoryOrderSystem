using API.Controllers;
using API.DTOs;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Tests;

public class OrdersControllerTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Create_ShouldDeductStockAndReturnOrder_WhenStockIsSufficient()
    {
        // Arrange
        await using var context = CreateInMemoryContext();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Monitor 4K",
            Sku = "MON-01",
            Price = 1000m,
            StockQuantity = 10
        };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var controller = new OrdersController(context);
        var request = new CreateOrderRequest(
            "klient@test.pl",
            new List<OrderItemRequest> { new(product.Id, 3) }
        );

        // Act
        var result = await controller.Create(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<OrderResponse>(okResult.Value);
        Assert.Equal(3000m, response.TotalAmount);

        var updatedProduct = await context.Products.FindAsync(product.Id);
        Assert.Equal(7, updatedProduct!.StockQuantity);
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenStockIsInsufficient()
    {
        // Arrange
        await using var context = CreateInMemoryContext();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Klawiatura",
            Sku = "KEY-01",
            Price = 500m,
            StockQuantity = 2
        };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var controller = new OrdersController(context);
        var request = new CreateOrderRequest(
            "klient@test.pl",
            new List<OrderItemRequest> { new(product.Id, 5) }
        );

        // Act
        var result = await controller.Create(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);

        var unchangedProduct = await context.Products.FindAsync(product.Id);
        Assert.Equal(2, unchangedProduct!.StockQuantity);
    }

    [Fact]
    public async Task Cancel_ShouldRestoreStockAndSetStatusCancelled()
    {
        // Arrange
        await using var context = CreateInMemoryContext();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Stacja dokująca",
            Sku = "DOCK-01",
            Price = 800m,
            StockQuantity = 5
        };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var controller = new OrdersController(context);
        var createResult = await controller.Create(new CreateOrderRequest(
            "klient@test.pl",
            new List<OrderItemRequest> { new(product.Id, 2) }
        ));
        var createdOrder = (OrderResponse)((OkObjectResult)createResult.Result!).Value!;

        // Act
        var cancelResult = await controller.Cancel(createdOrder.Id);

        // Assert
        Assert.IsType<NoContentResult>(cancelResult);

        var restoredProduct = await context.Products.FindAsync(product.Id);
        Assert.Equal(5, restoredProduct!.StockQuantity);

        var cancelledOrder = await context.Orders.FindAsync(createdOrder.Id);
        Assert.Equal(OrderStatus.Cancelled, cancelledOrder!.Status);
    }
}