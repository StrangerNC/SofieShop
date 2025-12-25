namespace Domain.Entities;

public class OrderItem:BaseEntity
{
    public required Guid OrderId { get; set; }

    public required Guid ProductVariantId { get; set; }
    public required ProductVariant ProductVariant { get; set; }

    public required string ProductName { get; set; }
    public required string Sku { get; set; }

    public required int Quantity { get; set; }
    public required decimal Price { get; set; }
}