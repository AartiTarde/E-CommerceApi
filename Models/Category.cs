namespace E_CommerceApi.Models
{
    public class Category
    {
        public long CategoryId { get; set; }

        public string Name { get; set; }
        public int? ParentCategoryId { get; set; }   // nullable is better
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }
}