namespace E_CommerceApi.DTOs
{
    public class CreateProductDto
    {
        public string Name { get; set; }

        public string Slug { get; set; }

        public long CategoryId { get; set; }

        public string Brand { get; set; }

        public string Description { get; set; }

        public List<CreateProductVariantDto> Variants { get; set; }

        public List<CreateProductImageDto> Images { get; set; }
    }
}