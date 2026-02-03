using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.EfRepository
{
    public class EfLicenceGroupDal : Repository<LicenceGroup>, ILicenceGroupDal
    {
        public EfLicenceGroupDal(EfContext context) : base(context)
        {
        }

        public async Task<List<LicenceGroup>> GetLicenceGroupDetail()
        {
            var result = await context.Set<LicenceGroup>().Include(x => x.Licences).ToListAsync();
            return result;
        }
    }
}
