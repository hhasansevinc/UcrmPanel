using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfMailParameterDal : Repository<MailParameter>, IMailParameterDal
{
    public EfMailParameterDal(EfContext _context) : base(_context)
    {
    }
}
