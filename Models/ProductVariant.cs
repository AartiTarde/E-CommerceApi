public class ProductVariant
{
    public long VariantId { get; set; }

    public long ProductId { get; set; }

    public string? SKU { get; set; }

    public string? Color { get; set; }

    public string? Size { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public Product Product { get; set; }
}