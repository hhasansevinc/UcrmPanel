using Domain.Abstract;


namespace Domain.Entities;

public class Distributor : BaseEntity
{
    public string? Name { get; set; } 
    public string? LogoUrl { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? DistributorTitle { get; set; }
    public string? Adress { get; set; }
    public int PostCode { get; set; }
    public int CityId { get; set; }
    public int DistrictId { get; set; }
    public bool IsEInvoicePayer { get; set; }
}
