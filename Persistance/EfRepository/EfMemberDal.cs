using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository
{
    public class EfMemberDal : Repository<Member>, IMemberDal
    {
        public EfMemberDal(EfContext context) : base(context)
        {
        }
    }
}
