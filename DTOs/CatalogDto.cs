namespace E_CommerceApi.DTOs
{
    public class CatalogDto
    {
        public long CategoryId { get; set; }
        public string Name { get; set; }
        public int? ParentCategoryId { get; set; }   // ✅ nullable
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }
}