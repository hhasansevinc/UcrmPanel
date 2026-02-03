using Domain.Abstract;
using Domain.Entities;

namespace Domain.Repositories;
public interface ITicketDal : IRepository<Ticket>
{
    Task<List<Ticket>> GetAllWithMemberAndDistributor();

}

