using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.EfRepository
{
    public class EfLicenceDal : Repository<Licence>, ILicenceDal
    {
        public EfLicenceDal(EfContext context) : base(context)
        {
        }

        public async Task<string> GetMemberLicenceCode(int MemberId, int UserId)
        {
             var keys = await context.LicenceKeys
                                     .Where(x => x.MemberId == MemberId
                                              && x.IsActivated == true
                                              && x.IsExpired == false
                                              && (x.CrmUserId == 0 || x.CrmUserId == UserId))
                                     .ToListAsync();
            var licenceIds = keys.Select(k => k.LicenceId).Distinct().ToList();
            var codes = await context.Licences.Where(x => licenceIds.Contains(x.Id)).Select(x => x.Code).ToListAsync();
            return string.Join(",", codes);
        }
        public async Task<DateTime> GetMemberLicenceEndDate(int MemberId, int? UserId)
        {
            var key = await context.LicenceKeys
                                    .Where(x => x.MemberId == MemberId
                                             && x.IsActivated == true
                                             && x.IsExpired == false
                                             && x.CrmUserId == UserId).OrderByDescending(x => x.ExpireDeadline).FirstOrDefaultAsync();
            return key?.ExpireDeadline ?? DateTime.Now;
        }
    }
}
