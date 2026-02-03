using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfLicenceSaleDal : Repository<LicenceSale>, ILicenceSaleDal
{
    public EfLicenceSaleDal(EfContext context) : base(context)
    {
    }
}
