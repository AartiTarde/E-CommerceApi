public class ProductImage
{
    public long ImageId { get; set; }

    public long ProductId { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsPrimary { get; set; }

    public Product Product { get; set; }
}