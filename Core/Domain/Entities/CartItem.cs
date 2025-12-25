namespace Domain.Entities;

public class CartItem:BaseEntity
{
    public required Guid CartId { get; set; }
    public required Cart Cart { get; set; }
    public required Guid ProductVariantId { get; set; }
    public required ProductVariant ProductVariant { get; set; }
    public required int Quantity { get; set; }
    
}