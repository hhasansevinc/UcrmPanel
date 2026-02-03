namespace Application.Features.LicenceFeature.GetLicenceGroupList;

public sealed record GetLicenceGroupListQueryResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
}
