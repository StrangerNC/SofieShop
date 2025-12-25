using Domain.Enums;

namespace Domain.Entities;

public class Order:BaseEntity
{
    public Guid? UserId { get; set; }
    public string UserPhone { get; set; }
    public required decimal TotalAmount { get; set; }
    public OrderStatus OrderStatus { get; set; } = OrderStatus.New;
    public required DeliveryInfo DeliveryData { get; set; }
    public ICollection<OrderItem> Items { get; set; } =   new List<OrderItem>();
    
}