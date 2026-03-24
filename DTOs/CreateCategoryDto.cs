public class CreateCategoryDto
{
    public string Name { get; set; }
    public int? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
}