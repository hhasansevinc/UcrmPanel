namespace Application.Features.LicenceFeature.GetMemberLicenceList;

public class GetMemberLicenceListQueryResponse
{
    public string LicenceCode { get; set; }
    public string Name { get; set; }
    public DateTime ExpirationDate { get; set; }
}
