using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfAgentDal : Repository<Agent>, IAgentDal
{
    public EfAgentDal(EfContext context) : base(context)
    {
    }
}
