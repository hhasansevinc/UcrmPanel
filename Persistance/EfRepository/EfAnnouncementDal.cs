using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository
{
    public class EfAnnouncementDal : Repository<Announcement>, IAnnouncementDal
    {
        public EfAnnouncementDal(EfContext context) : base(context)
        {
        }
    }
}
