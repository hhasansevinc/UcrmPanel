namespace Application.Features.LicenceFeature.GetLicenceList;

public class GetLicenceListQueryResponse
{
    public string Name { get; set; }
    public string ColorCode { get; set; }
    public List<CrmLicenceInfo> licences { get; set; }
}

public class CrmLicenceInfo
{
    public int LicenceId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }
    public decimal MemberPrice { get; set; }
    public decimal DistributorPrice { get; set; }
    public int PeriodeDay { get; set; }
    public int ValidityMountCount { get; set; }
    public int LicenceGroupId { get; set; }

}