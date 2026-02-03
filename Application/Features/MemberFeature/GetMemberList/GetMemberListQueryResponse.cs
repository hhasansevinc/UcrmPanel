namespace Application.Features.MemberFeature.GetMemberList;

public sealed class GetMemberListQueryResponse
{
    public int Id { get; set; }
    public int MemberNumber { get; set; }
    public string FirmName { get; set; }
    public string ContactPerson { get; set; }
    public string PhoneNumber { get; set; }
    public string EmailAdress { get; set; }
    public string MemberHost { get; set; }
    public string MemberPort { get; set; }
    public int IntegratedProgram { get; set; }
}
