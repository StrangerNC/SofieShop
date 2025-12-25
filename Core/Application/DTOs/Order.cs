using Domain.Entities;

namespace Application.DTOs;

public record CreateOrderRequest(
    DeliveryInfo DeliveryData,
    List<OrderItem> Items
);