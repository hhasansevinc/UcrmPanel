using System.Linq.Expressions;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfBasketItemDal : Repository<BasketItem>, IBasketItemDal
{
    public EfBasketItemDal(EfContext context) : base(context)
    {

    }

    public async Task<List<BasketItem>> GetWhereBasketWithLicenceAsync(Expression<Func<BasketItem, bool>> expression, CancellationToken cancellationToken = default)
    {
        return await context.Set<BasketItem>().Where(expression).Include(x => x.Licence).OrderBy(x=>x.Id).ToListAsync(cancellationToken);
    }
}
