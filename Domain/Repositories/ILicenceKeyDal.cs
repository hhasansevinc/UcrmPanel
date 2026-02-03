using Domain.Abstract;
using Domain.Dtos.LicenceDtos;
using Domain.Entities;

namespace Domain.Repositories;

public interface ILicenceKeyDal : IRepository<LicenceKey>
{
    Task<List<DistributorLicence>> GetDistributorLicenceList(bool onlyActiveKey, int DistributorId);
    Task UpdateLicenceKeysAsync(List<LicenceKey> licenceKeys);
    Task<LicenceKey> GetAvailableKey(int licenceId);
}
