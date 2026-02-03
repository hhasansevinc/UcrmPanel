using Domain.Abstract;
using Domain.Dtos.LicenceDtos;
using Domain.Entities;

namespace Domain.Repositories;

public interface ILicencePriceDal : IRepository<LicencePrice>
{
    Task<LicencePriceDto> GetLicencePriceByDate(int LicenceId, DateTime dateTime); 
}
