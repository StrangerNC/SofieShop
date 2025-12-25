namespace Application.DTOs;

public record ProductListDto(
    Guid Id,
    string Name,
    string CategoryName,
    decimal MinPrice,
    string? MainImage
);

public record ProductDetailDto(
    Guid Id,
    string Name,
    string Description,
    Dictionary<string, string> BaseAttributes,
    List<ProductVariantDto> Variants
);

public record ProductVariantDto(
    Guid Id,
    string Sku,
    decimal Price,
    decimal? OldPrice,
    int Stock,
    Dictionary<string, string> Attributes,
    List<string> Images
);