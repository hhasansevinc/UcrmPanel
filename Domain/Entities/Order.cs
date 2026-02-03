using Domain.Abstract;
using Domain.Enums;

namespace Domain.Entities;

public class Order : BaseEntity
{
    public int ConfirmedUserId { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public int OrderNumber { get; set; }
    public OrderStep OrderStep { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public int DistributorId { get; set; }
    public decimal TotalAmount { get; set; }
    public int PaymentDueDayCount { get; set; }
    public int ResponsibilityCenter { get; set; }
    public List<OrderItem> OrderItems { get; set; }
}

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int RowNumber { get; set; }
    public Order Order { get; set; }
    public int LicenceId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Note { get; set; }
}

