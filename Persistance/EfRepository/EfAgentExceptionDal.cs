using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfAgentExceptionDal : Repository<AgentException>, IAgentExceptionDal
{
    public EfAgentExceptionDal(EfContext _context) : base(_context)
    {
    }
}
