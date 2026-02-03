using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfOrderDal : Repository<Order>, IOrderDal
{
    public EfOrderDal(EfContext _context) : base(_context)
    {
    }

    public async Task<int> GetAvailableOrderNumber()
    {
       return (await context.Set<Order>()
            .MaxAsync(o => (int?)o.OrderNumber) ?? 0) + 1;


    }
}
