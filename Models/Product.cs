using EcommerceAdmin.Models;

public class Product
{
    public long ProductId { get; set; }

    public string? Name { get; set; }

    public string? Slug { get; set; }

    public long CategoryId { get; set; }

    public string? Brand { get; set; }

    public string? Description { get; set; }

    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}