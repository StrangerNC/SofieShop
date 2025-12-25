using Domain.Enums;

namespace Domain.Entities;

public class DeliveryInfo : BaseEntity
{
    public required DeliveryMethod Method { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Comment { get; set; }
}