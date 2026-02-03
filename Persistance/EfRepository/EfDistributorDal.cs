using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfDistributorDal : Repository<Distributor>, IDistributorDal
{
    public EfDistributorDal(EfContext context) : base(context)
    {
    }
}
