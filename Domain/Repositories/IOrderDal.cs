using Domain.Abstract;
using Domain.Entities;

namespace Domain.Repositories;

public interface IOrderDal : IRepository<Order>
{
    Task<int> GetAvailableOrderNumber();
}
