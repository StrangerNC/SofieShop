namespace Application.DTOs;

public record AddToCartRequest(
    Guid VariantId,
    int Quantity
);

public record CartDto(
    Guid Id,
    List<CartItemDto> Items,
    decimal TotalPrice
);

public record CartItemDto(
    Guid ItemId,
    Guid VariantId,
    string ProductName,
    string VariantInfo,
    decimal Price,
    int Quantity,
    string ImageUrl
);