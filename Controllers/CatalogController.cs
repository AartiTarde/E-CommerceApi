using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAdmin.Data;
using EcommerceAdmin.Models;
using E_CommerceApi.DTOs;
using E_CommerceApi.Models;
using System.Xml.Linq;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        private readonly EcommerceDbContext _context;


        //parameterized constructor intialize here 
        public CatalogController(EcommerceDbContext context)
        {
            _context = context;
        }

        //Get - all catalog data
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CatalogDto>>> GetCategorie()
        {
            var categories = await _context.Categories
               .Select(p => new CatalogDto
               {
                   CategoryId = p.CategoryId,
                   Name = p.Name,
                   ParentCategoryId = p.ParentCategoryId,
                   IsActive = p.IsActive,
                   DisplayOrder = p.DisplayOrder
               })
               .ToListAsync();

            return Ok(categories);
        }

        //search category by id 
        [HttpGet("{categoryid}")]
        public async Task<ActionResult<IEnumerable<CatalogDto>>> GetCategory(int categoryid)
        {
            var category = await _context.Categories
                .Where(p => p.CategoryId == categoryid)
                .Select(p => new CatalogDto
                {
                    CategoryId = p.CategoryId,
                    Name = p.Name,
                    ParentCategoryId = p.ParentCategoryId,
                    IsActive = p.IsActive,
                    DisplayOrder = p.DisplayOrder
                })
                .FirstOrDefaultAsync();

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        //search category by name
        [HttpGet("name/{name}")]
        public async Task<ActionResult<IEnumerable<CatalogDto>>> GetCategoryByName(string name)
        {
            var category = await _context.Categories
                .Where(p => p.Name == name)
                .Select(p => new CatalogDto
                {
                    CategoryId = p.CategoryId,
                    Name = p.Name,
                    ParentCategoryId = p.ParentCategoryId,
                    IsActive = p.IsActive,
                    DisplayOrder = p.DisplayOrder
                })
                .FirstOrDefaultAsync();

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        //Post - post all data 
        [HttpPost]
        public async Task<IActionResult> UploadCategory(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                ParentCategoryId = dto.ParentCategoryId,
                IsActive = dto.IsActive,
                DisplayOrder = dto.DisplayOrder
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategorie),
                new { id = category.CategoryId }, category);
        }

        //delete category 
        [HttpDelete("{categoryid}")]
        public async Task<IActionResult> DeleteCategory(long categoryid)
        {
            var category = await _context.Categories.FindAsync(categoryid);
            if (category == null)
                return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProduct(long id, CreateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            category.Name = dto.Name;
            category.ParentCategoryId = dto.ParentCategoryId;
            category.IsActive = dto.IsActive;
            category.DisplayOrder = dto.DisplayOrder;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
  