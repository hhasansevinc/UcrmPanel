namespace Domain.Dtos.LicenceDtos;

public class DistributorLicence
{
    public int LicenceId { get; set; }
    public string LicenceName { get; set; }
    public int LicenceGroupId { get; set; }
    public string LicenceGroupName { get; set; }
    public string LicenceKeyNumber { get; set; }
    public int? UsedMemberId { get; set; }
    public string? UsedMember { get; set; }
    public bool IsActivated { get; set; }
    public bool IsExpired { get; set; }
    public DateTime? ExpireDeadline { get; set; }
    public DateTime? ActivationDate { get; set; }
}
