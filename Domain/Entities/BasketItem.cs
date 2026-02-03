using Domain.Abstract;


namespace Domain.Entities;

public class BasketItem : BaseEntity
{
    public int LicenceId { get; set; }
    public Licence Licence { get; set; }
    public int BasketId { get; set; }
    public Basket Basket { get; set; }
    public int LicenceQuantity { get; set; }
    public int CrmUserId { get; set; }
    public string Description { get; set; }
}
