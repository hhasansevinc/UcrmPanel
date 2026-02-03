using Domain.Abstract;
using Domain.Enums;

namespace Domain.Entities;

public class LicencePrice : BaseEntity
{
    public int LicenceId { get; set; }
    public Licence Licence { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal NetPrice { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public PriceType PriceType { get; set; }
}
