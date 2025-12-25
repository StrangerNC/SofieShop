namespace Domain.Entities;

public class Category:BaseEntity
{
    public required string Name { get; set; }
    public string? Slug { get; set; }
    public Guid? ParentId { get; set; }
    public required string Path { get; set; }
    public ICollection<Product> Products { get; set; } =  new List<Product>();
}