using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfTicketDal : Repository<Ticket>, ITicketDal
{
    public EfTicketDal(EfContext context) : base(context)
    {
    }

    public async Task<List<Ticket>> GetAllWithMemberAndDistributor()
    {
        return await context.Set<Ticket>().Include(x=>x.Member).ThenInclude(x=>x.CreatedDistributor).ToListAsync();
    }
}
