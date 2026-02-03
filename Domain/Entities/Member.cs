using Domain.Abstract;
using Domain.Enums;

namespace Domain.Entities;

public class Member : BaseEntity
{
    public int MemberNumber { get; set; }
    public string FirmName { get; set; }
    public string ContactPerson { get; set; }
    public string PhoneNumber { get; set; }
    public string EmailAdress { get; set; }
    public string MemberHost { get; set; }
    public string MemberPort { get; set; }
    public IntegrationPrograms IntegratedProgram { get; set; }
    public int CreatedDistributorId { get; set; }
    public DateTime EndEntegrationDate { get; set; }
    public Distributor CreatedDistributor { get; set; }
}
