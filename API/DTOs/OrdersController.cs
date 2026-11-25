using API.DTOs;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAll()
    {
        var orders = await _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var response = orders.Select(MapToResponse);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
            return BadRequest("Zamówienie musi zawierać przynajmniej jeden produkt.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerEmail = request.CustomerEmail,
                Status = OrderStatus.New,
                CreatedAt = DateTime.UtcNow
            };

            decimal totalAmount = 0;

            foreach (var itemReq in request.Items)
            {
                if (itemReq.Quantity <= 0)
                    return BadRequest("Ilość sztuk musi być większa od zera.");

                var product = await _context.Products.FindAsync(itemReq.ProductId);
                if (product is null)
                    return NotFound($"Nie znaleziono produktu o ID: {itemReq.ProductId}");

                if (product.StockQuantity < itemReq.Quantity)
                    return BadRequest($"Niewystarczający stan magazynowy dla '{product.Name}'. Dostępne: {product.StockQuantity}, zamówiono: {itemReq.Quantity}.");

                product.StockQuantity -= itemReq.Quantity;

                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Product = product,
                    Quantity = itemReq.Quantity,
                    UnitPrice = product.Price
                };

                order.Items.Add(orderItem);
                totalAmount += product.Price * itemReq.Quantity;
            }

            order.TotalAmount = totalAmount;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(MapToResponse(order));
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order is null)
                return NotFound("Nie znaleziono zamówienia.");

            if (order.Status == OrderStatus.Cancelled)
                return BadRequest("Zamówienie jest już anulowane.");

            if (order.Status == OrderStatus.Shipped)
                return BadRequest("Nie można anulować wysłanego zamówienia.");

            foreach (var item in order.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product is not null)
                {
                    product.StockQuantity += item.Quantity;
                }
            }

            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return NoContent();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static OrderResponse MapToResponse(Order order) => new(
        order.Id,
        order.CustomerEmail,
        order.Status,
        order.TotalAmount,
        order.CreatedAt,
        order.Items.Select(i => new OrderItemResponse(
            i.ProductId,
            i.Product.Name,
            i.Quantity,
            i.UnitPrice
        )).ToList()
    );
}