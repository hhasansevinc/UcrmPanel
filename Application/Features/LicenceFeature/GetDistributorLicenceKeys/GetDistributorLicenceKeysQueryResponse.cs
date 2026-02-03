namespace Application.Features.LicenceFeature.GetDistributorLicenceKeys;

public class GetDistributorLicenceKeysQueryResponse
{
    public int LicenceId { get; set; }
    public string LicenceName { get; set; } = string.Empty;
    public int LicenceGroupId { get; set; }
    public string LicenceGroupName { get; set; } = string.Empty;
    public string LicenceKeyNumber { get; set; } = string.Empty;
    public int UsedMemberId { get; set; }
    public string UsedMember { get; set; } = string.Empty;
    public bool IsActivated { get; set; }
    public bool IsExpired { get; set; }
    public DateTime ExpireDeadline { get; set; }
    public DateTime ActivationDate { get; set; }

}
