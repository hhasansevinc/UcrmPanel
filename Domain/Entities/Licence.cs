using Domain.Abstract;

namespace Domain.Entities;

public class Licence : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }
    public int PeriodeDay { get; set; }
    public int ValidityMountCount { get; set; }
    public int LicenceGroupId { get; set; } 
    public LicenceGroup LicenceGroup { get; set; }
    public List<LicenceKey> LicenceKeys { get; set; }
    public List<LicencePrice> LicencePrices { get; set; }
}
