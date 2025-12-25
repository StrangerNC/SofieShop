namespace Domain.Entities;

public class ProductVariant : BaseEntity
{
    public required Guid ProductId { get; set; }
    public required Product Product { get; set; }

    public required string Sku { get; set; }

    public required decimal Price { get; set; }
    public decimal? OldPrice { get; set; }

    public required int StockQuantity { get; set; }

    public Dictionary<string, string> Attributes { get; set; } = new();

    public List<string> ImageUrls { get; set; } = new();
}