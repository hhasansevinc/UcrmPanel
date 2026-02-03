using System.Linq.Expressions;
using Domain.Abstract;
using Domain.Entities;

namespace Domain.Repositories;
public interface IBasketItemDal : IRepository<BasketItem>
{
    Task<List<BasketItem>> GetWhereBasketWithLicenceAsync(Expression<Func<BasketItem, bool>> expression, CancellationToken cancellationToken);
}
