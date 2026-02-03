namespace Application.Features.MemberFeature.GetMemberInvoiceInfos;

public class GetMemberInvoiceInfosQueryResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TaxOffice { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string AddressStreet { get; set; } = string.Empty;
    public string AddressDistrict { get; set; } = string.Empty;
    public string AddressAvenue { get; set; } = string.Empty;
    public int AddressPostalCode { get; set; } 
    public string AddressCity { get; set; } = string.Empty;
    public string AddressTown { get; set; } = string.Empty;
    public string AddressCountry { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsEInvoiceRegistered { get; set; }
    public bool IsDefaultInfo { get; set; }
    public string EmailAddress { get; set; } = string.Empty;
}
