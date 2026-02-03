using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfOrderItemDal : Repository<OrderItem>, IOrderItemDal
{
    public EfOrderItemDal(EfContext _context) : base(_context)
    {
    }
}
