namespace Domain.Entities;

public class Product : BaseEntity
{
    public required string Name { get; set; }
    public required string Description { get; set; }

    public required Guid CategoryId { get; set; }
    public required Category Category { get; set; }

    public required Dictionary<string, string> BaseAttributes { get; set; }
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
}