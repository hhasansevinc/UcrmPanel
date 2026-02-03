using Domain.Dtos.LicenceDtos;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.EfRepository;

public class EfLicenceKeyDal : Repository<LicenceKey>, ILicenceKeyDal
{
    public EfLicenceKeyDal(EfContext context) : base(context)
    {
    }

    public async Task<LicenceKey> GetAvailableKey(int licenceId)
    {
        return await context.LicenceKeys
                             .Where(lk => lk.LicenceId == licenceId &&
                                          !lk.IsActivated &&
                                          !lk.IsExpired &&
                                          lk.DeleteAt == null &&
                                          lk.SaleId == null)
                             .OrderBy(lk => lk.CreateAt)
                             .FirstOrDefaultAsync();
    }

    public async Task<List<DistributorLicence>> GetDistributorLicenceList(bool onlyActiveKey, int DistributorId)
    {
        var query = from lk in context.LicenceKeys
                    join l in context.Licences on lk.LicenceId equals l.Id
                    join lg in context.LicenceGroups on l.LicenceGroupId equals lg.Id
                    join m in context.Members on lk.MemberId equals m.Id into memberGroup
                    from m in memberGroup.DefaultIfEmpty()
                    where
                        ((onlyActiveKey == true && lk.IsActivated == true) || onlyActiveKey != true) &&
                        lk.DistributorId == DistributorId
                    select new DistributorLicence
                    {
                        LicenceId = lk.LicenceId,
                        LicenceName = l.Name,
                        LicenceGroupId = lg.Id,
                        LicenceGroupName = lg.Name,
                        LicenceKeyNumber = lk.LicenceKeyNumber,
                        UsedMemberId = lk.MemberId,
                        UsedMember = m != null ? m.FirmName : null,
                        IsActivated = lk.IsActivated,
                        IsExpired = lk.IsExpired,
                        ExpireDeadline = lk.ExpireDeadline,
                        ActivationDate = lk.ActivationDate
                    };
        return await query.ToListAsync();
    }

    public async Task UpdateLicenceKeysAsync(List<LicenceKey> licenceKeys)
    {
        foreach (var newEntity in licenceKeys)
        {
            var trackedEntity = await context.Set<LicenceKey>().FindAsync(newEntity.Id);
            if (trackedEntity != null)
            {
                // EF'nin takip ettiği nesneyi güncelle
                context.Entry(trackedEntity).CurrentValues.SetValues(newEntity);
            }
            else
            {
                // Takip edilmiyorsa yeni olarak ekle (veya UpdateRange’e dahil et)
                context.Set<LicenceKey>().Update(newEntity);
            }
        }

        await context.SaveChangesAsync();
    }
}
