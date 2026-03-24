using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAdmin.Data;
using E_CommerceApi.DTOs;
using E_CommerceApi.Models;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
            private readonly EcommerceDbContext _context;

            public InventoryController(EcommerceDbContext context)
            {
                _context = context;
            }

            // GET: api/inventory
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var data = await _context.Inventories.ToListAsync();
                return Ok(data);
            }

            // GET: api/inventory/5
            [HttpGet("{id:long}")]
            public async Task<IActionResult> GetById(long id)
            {
                var inventory = await _context.Inventories.FindAsync(id);

                if (inventory == null)
                    return NotFound();

                return Ok(inventory);
            }

            // POST: api/inventory
            [HttpPost]
            public async Task<IActionResult> Create(CreateInventory dto)
            {
                // Validate Variant
                var variantExists = await _context.ProductVariants
                    .AnyAsync(v => v.VariantId == dto.VariantId);

                if (!variantExists)
                    return BadRequest("Invalid VariantId.");

                // Validate Warehouse
                var warehouseExists = await _context.Warehouses
                    .AnyAsync(w => w.WarehouseId == dto.WarehouseId);

                if (!warehouseExists)
                    return BadRequest("Invalid WarehouseId.");

                // Check duplicate (VariantId + WarehouseId)
                var exists = await _context.Inventories
                    .AnyAsync(i => i.VariantId == dto.VariantId &&
                                   i.WarehouseId == dto.WarehouseId);

                if (exists)
                    return BadRequest("Inventory already exists for this Variant & Warehouse.");

                var inventory = new Inventory
                {
                    VariantId = dto.VariantId,
                    WarehouseId = dto.WarehouseId,
                    StockQuantity = dto.StockQuantity,
                    ReservedQuantity = 0,
                    //ReorderLevel = dto.ReorderLevel
                };

                _context.Inventories.Add(inventory);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById),
                    new { id = inventory.InventoryId }, inventory);
            }

            // PUT: api/inventory/5
            [HttpPut("{id:long}")]
            public async Task<IActionResult> UpdateStock(long id, UpdateStockDto dto)
            {
                var inventory = await _context.Inventories.FindAsync(id);

                if (inventory == null)
                    return NotFound();

                if (dto.StockQuantity < 0 || dto.ReservedQuantity < 0)
                    return BadRequest("Stock values cannot be negative.");

                inventory.StockQuantity = dto.StockQuantity;
                inventory.ReservedQuantity = dto.ReservedQuantity;

                await _context.SaveChangesAsync();

                return NoContent();
            }

        // POST: api/inventory/reserve
        [HttpPost("reserve")]
        public async Task<IActionResult> ReserveStock(
            [FromQuery] long variantId,
            [FromQuery] int quantity)
        {
            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(i => i.VariantId == variantId);

            if (inventory == null)
                return NotFound("Inventory not found.");

            var available = inventory.StockQuantity - inventory.ReservedQuantity;

            if (available < quantity)
                return BadRequest("Insufficient stock.");

            inventory.ReservedQuantity += quantity;

            await _context.SaveChangesAsync();

            return Ok("Stock reserved successfully.");
        }
    }
}
