namespace Application.Features.MemberFeature.GetMember;

public sealed class GetMemberQueryResponse
{
    public int MemberNumber { get; set; }
    public string? FirmName { get; set; }
    public string? ContactPerson { get; set; }
    public string? PhoneNumber { get; set; }
    public string? EmailAdress { get; set; }
    public string? MemberHost { get; set; }
    public string? MemberPort { get; set; }
    public string? IntegratedProgramName { get; set; }
    public int CreatedDistributorId { get; set; }
    public string? CreatedDistributorName { get; set; }
    public string? CreatedUserName { get; set; }
    public int CreatedUserId { get; set; }
    public bool Status { get; set; }
}
