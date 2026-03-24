using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAdmin.Data;
using EcommerceAdmin.Models;
using E_CommerceApi.DTOs;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public ProductsController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Slug = p.Slug,
                    Brand = p.Brand,

                    Variants = p.Variants.Select(v => new ProductVariantDto
                    {
                        VariantId = v.VariantId,
                        SKU = v.SKU,
                        Color = v.Color,
                        Size = v.Size,
                        Price = v.Price,
                        StockQuantity = v.StockQuantity
                    }).ToList(),

                    Images = p.Images.Select(i => new ProductImageDto
                    {
                        ImageId = i.ImageId,
                        ImageUrl = i.ImageUrl,
                        IsPrimary = i.IsPrimary
                    }).ToList()
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(long id)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Where(p => p.ProductId == id)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Slug = p.Slug,
                    Brand = p.Brand,

                    Variants = p.Variants.Select(v => new ProductVariantDto
                    {
                        VariantId = v.VariantId,
                        SKU = v.SKU,
                        Color = v.Color,
                        Size = v.Size,
                        Price = v.Price,
                        StockQuantity = v.StockQuantity
                    }).ToList(),

                    Images = p.Images.Select(i => new ProductImageDto
                    {
                        ImageId = i.ImageId,
                        ImageUrl = i.ImageUrl,
                        IsPrimary = i.IsPrimary
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = new Product
            {
                Name = dto.Name,
                Slug = dto.Slug,
                CategoryId = dto.CategoryId,
                Brand = dto.Brand,
                Description = dto.Description,
                Variants = new List<ProductVariant>(),
                Images = new List<ProductImage>()
            };

            // Add variants
            if (dto.Variants != null)
            {
                foreach (var v in dto.Variants)
                {
                    product.Variants.Add(new ProductVariant
                    {
                        SKU = v.SKU,
                        Color = v.Color,
                        Size = v.Size,
                        Price = v.Price,
                        StockQuantity = v.StockQuantity
                    });
                }
            }

            // Add images
            if (dto.Images != null)
            {
                foreach (var i in dto.Images)
                {
                    product.Images.Add(new ProductImage
                    {
                        ImageUrl = i.ImageUrl,
                        IsPrimary = i.IsPrimary
                    });
                }
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct),
                new { id = product.ProductId }, product);
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProduct(long id, [FromBody] UpdateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            product.Name = dto.Name;
            product.Slug = dto.Slug;
            product.Brand = dto.Brand;
            product.Description = dto.Description;
            product.CategoryId = dto.CategoryId;

            // Ensure collections are not null
            product.Variants ??= new List<ProductVariant>();
            product.Images ??= new List<ProductImage>();

            // Update variants
            product.Variants.Clear();
            if (dto.Variants != null)
            {
                foreach (var v in dto.Variants)
                {
                    product.Variants.Add(new ProductVariant
                    {
                        SKU = v.SKU,
                        Color = v.Color,
                        Size = v.Size,
                        Price = v.Price,
                        StockQuantity = v.StockQuantity
                    });
                }
            }

            // Update images
            product.Images.Clear();
            if (dto.Images != null)
            {
                foreach (var i in dto.Images)
                {
                    product.Images.Add(new ProductImage
                    {
                        ImageUrl = i.ImageUrl,
                        IsPrimary = i.IsPrimary
                    });
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(long id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}