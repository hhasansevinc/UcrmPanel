using Domain.Abstract;


namespace Domain.Entities;

public class WebSiteForm : BaseEntity
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string FirmName { get; set; }
    public string Message { get; set; }
    public bool isDemoRequest { get; set; }
}
