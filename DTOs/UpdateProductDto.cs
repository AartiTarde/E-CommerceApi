using E_CommerceApi.DTOs;

public class UpdateProductDto
{
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Brand { get; set; }
    public string Description { get; set; }
    public long CategoryId { get; set; }

    public List<ProductVariantDto>? Variants { get; set; }
    public List<ProductImageDto>? Images { get; set; }
}