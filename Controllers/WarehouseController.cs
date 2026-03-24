using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAdmin.Data;
using E_CommerceApi.Models;
using E_CommerceApi.DTOs;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public WarehouseController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/warehouse
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var warehouses = await _context.Warehouses.ToListAsync();
            return Ok(warehouses);
        }

        // GET: api/warehouse/1
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);

            if (warehouse == null)
                return NotFound();

            return Ok(warehouse);
        }

        // POST: api/warehouse
        [HttpPost]
        public async Task<IActionResult> Create(CreateWarehouseDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Warehouse name is required.");

            var warehouse = new Warehouse
            {
                Name = dto.Name,
                Location = dto.Location,
                IsActive = dto.IsActive
            };

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = warehouse.WarehouseId },
                warehouse);
        }

        // PUT: api/warehouse/1
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, UpdateWarehouseDto dto)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);

            if (warehouse == null)
                return NotFound();

            warehouse.Name = dto.Name;
            warehouse.Location = dto.Location;
            warehouse.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/warehouse/1
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);

            if (warehouse == null)
                return NotFound();

            // Prevent delete if inventory exists
            var hasInventory = await _context.Inventories
                .AnyAsync(i => i.WarehouseId == id);

            if (hasInventory)
                return BadRequest("Cannot delete warehouse with existing inventory.");

            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}