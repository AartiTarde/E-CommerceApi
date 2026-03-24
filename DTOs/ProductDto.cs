namespace E_CommerceApi.DTOs
{
    public class ProductDto
    {
        public long ProductId { get; set; }

        public string Name { get; set; }

        public string Slug { get; set; }

        public string Brand { get; set; }

        public List<ProductVariantDto> Variants { get; set; }

        public List<ProductImageDto> Images { get; set; }
    }
}