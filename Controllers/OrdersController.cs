using E_CommerceApi.Models;
using EcommerceAdmin.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

[Route("api/orders")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly EcommerceDbContext _context;

    public OrdersController(EcommerceDbContext context)
    {
        _context = context;
    }

    /*[HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
    {
        var order = new Order
        {
            UserId = dto.UserId,
            TotalAmount = dto.TotalAmount,
            PaymentStatus = dto.PaymentStatus,
            ShippingStatus = dto.ShippingStatus,
            OrderStatus = "Pending",
            OrderNumber = Guid.NewGuid().ToString()
        };

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        return Ok(order);
    }
    */
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
    {
        // Optional: validate product exists
        var productExists = await _context.Products
            .AnyAsync(p => p.ProductId == dto.ProductId);

        if (!productExists)
            return BadRequest("Invalid ProductId");

        var order = new Order
        {
            UserId = dto.UserId,
            ProductId = dto.ProductId, // ✅ Added
            TotalAmount = dto.TotalAmount,
            PaymentStatus = dto.PaymentStatus,
            ShippingStatus = dto.ShippingStatus,
            OrderStatus = "Pending",
            OrderNumber = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return Ok(order);
    }
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _context.Orders
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(long id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
            return NotFound();

        return Ok(order);
    }

    [HttpPut("update-status")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateOrderStatusDto request)
    {
        var order = await _context.Orders.FindAsync(request.OrderId);

        if (order == null)
            return NotFound("Order not found");

        var currentStatus = order.OrderStatus;

        var validTransition = await _context.OrderStateTransitions
            .AnyAsync(t => t.FromStatus == currentStatus && t.ToStatus == request.NewStatus);

        if (!validTransition)
            return BadRequest("Invalid state transition");

        order.OrderStatus = request.NewStatus;

        _context.OrderStatusHistories.Add(new OrderStatusHistory
        {
            OrderId = request.OrderId,
            OldStatus = currentStatus,
            NewStatus = request.NewStatus,
            ChangedByAdminId = request.AdminId
        });

        await _context.SaveChangesAsync();

        return Ok(order);
    }
    [HttpGet("history/{orderId}")]
    public async Task<IActionResult> GetOrderHistory(long orderId)
    {
        var history = await _context.OrderStatusHistories
            .Where(h => h.OrderId == orderId)
            .OrderByDescending(h => h.ChangedAt)
            .ToListAsync();

        return Ok(history);
    }
}