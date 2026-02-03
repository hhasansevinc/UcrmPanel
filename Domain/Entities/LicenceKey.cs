using Domain.Abstract;


namespace Domain.Entities;

public class LicenceKey : BaseEntity
{
    public int LicenceId { get; set; }
    public int DistributorId { get; set; }
    public int MemberId { get; set; }
    public string LicenceKeyNumber { get; set; }
    public bool IsActivated { get; set; }
    public bool IsExpired { get; set; }
    public DateTime ExpireDeadline { get; set; }
    public DateTime ActivationDate { get; set; }
    public int? SaleId { get; set; }
    public int? CrmUserId { get; set; }
}
