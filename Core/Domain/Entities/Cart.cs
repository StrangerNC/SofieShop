namespace Domain.Entities;

public class Cart : BaseEntity
{
    public required Guid UserId { get; set; }
    public required User User { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}