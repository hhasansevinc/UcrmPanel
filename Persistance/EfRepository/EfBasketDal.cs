using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;
namespace Persistance.EfRepository
{
    public class EfBasketDal : Repository<Basket>, IBasketDal
    {
        public EfBasketDal(EfContext context) : base(context)
        {
        }
    }
}
