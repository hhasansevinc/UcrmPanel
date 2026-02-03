using Domain.Abstract;


namespace Domain.Entities;

public class LicenceGroup : BaseEntity
{
    public string? Name { get; set; }
    public string? ColorCode { get; set; }

    public List<Licence> Licences { get; set; }
}
