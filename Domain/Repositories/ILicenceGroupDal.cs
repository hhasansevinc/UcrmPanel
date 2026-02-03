using Domain.Abstract;
using Domain.Entities;

namespace Domain.Repositories;
public interface ILicenceGroupDal : IRepository<LicenceGroup>
    {
        Task<List<LicenceGroup>> GetLicenceGroupDetail();
    }

