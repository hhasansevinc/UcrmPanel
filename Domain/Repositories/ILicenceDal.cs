using Domain.Abstract;
using Domain.Entities;

namespace Domain.Repositories;
public interface ILicenceDal : IRepository<Licence>
{
    Task<string> GetMemberLicenceCode(int MemberId , int UserId);
    Task<DateTime> GetMemberLicenceEndDate(int MemberId, int? UserId);
}

