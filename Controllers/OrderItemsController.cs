using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAdmin.Data;
using E_CommerceApi.Models;
using E_CommerceApi.DTOs;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public OrderItemsController(EcommerceDbContext context)
        {
            _context = context;
        }

        // POST: api/orderitems
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderItemDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Validate Order
                var order = await _context.Orders.FindAsync(dto.OrderId);
                if (order == null)
                    return BadRequest("Invalid OrderId");

                // 2. Validate Product
                var product = await _context.Products.FindAsync(dto.ProductId);
                if (product == null)
                    return BadRequest("Invalid ProductId");

                // 3. ATOMIC INVENTORY RESERVE (FIXED TABLE NAME)
                var updated = await _context.Database.ExecuteSqlRawAsync(@"
                    UPDATE inventory
                    SET ReservedQuantity = ReservedQuantity + {0}
                    WHERE VariantId = {1}
                    AND (StockQuantity - ReservedQuantity) >= {0}",
                    dto.Quantity, dto.VariantId);

                if (updated == 0)
                {
                    await transaction.RollbackAsync();
                    return BadRequest("Out of stock or inventory not found");
                }

                // 4. Get Variant Price
                var variant = await _context.ProductVariants
                    .FirstOrDefaultAsync(v => v.VariantId == dto.VariantId);

                if (variant == null)
                {
                    await transaction.RollbackAsync();
                    return BadRequest("Invalid VariantId");
                }

                // 5. Create OrderItem
                var orderItem = new OrderItem
                {
                    OrderId = dto.OrderId,
                    ProductId = dto.ProductId,
                    VariantId = dto.VariantId,
                    Quantity = dto.Quantity,
                    Price = variant.Price
                };

                _context.OrderItems.Add(orderItem);

                // 6. Update Order Total
                order.TotalAmount += orderItem.TotalPrice;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(orderItem);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/orderitems/order/5
        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetByOrder(long orderId)
        {
            var items = await _context.OrderItems
                .Where(x => x.OrderId == orderId)
                .ToListAsync();

            return Ok(items);
        }

        // DELETE: api/orderitems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var item = await _context.OrderItems.FindAsync(id);
                if (item == null)
                    return NotFound();

                // SAFE RELEASE STOCK
                await _context.Database.ExecuteSqlRawAsync(@"
                    UPDATE inventory
                    SET ReservedQuantity = 
                        CASE 
                            WHEN ReservedQuantity >= {0} THEN ReservedQuantity - {0}
                            ELSE 0
                        END
                    WHERE VariantId = {1}",
                    item.Quantity, item.VariantId);

                _context.OrderItems.Remove(item);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
        }
   
    }
}