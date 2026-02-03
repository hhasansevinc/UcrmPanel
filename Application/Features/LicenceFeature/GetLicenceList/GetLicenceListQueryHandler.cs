using Application.ResultPattern;
using Domain.Dtos.LicenceDtos;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.LicenceFeature.GetLicenceList;

public class GetLicenceListQueryHandler(ILicenceGroupDal licenceGroupDal , ILicencePriceDal licencePriceDal) : IRequestHandler<GetLicenceListQuery, DataResult<List<GetLicenceListQueryResponse>>>
{
    public async Task<DataResult<List<GetLicenceListQueryResponse>>> Handle(GetLicenceListQuery request, CancellationToken cancellationToken)
    {
        List<LicenceGroup> result = await licenceGroupDal.GetLicenceGroupDetail();

        var list = new List<GetLicenceListQueryResponse>();

        foreach (var group in result)
        {
            var licences = new List<CrmLicenceInfo>();

            foreach (var licence in group.Licences)
            {
                LicencePriceDto price = await licencePriceDal.GetLicencePriceByDate(licence.Id, DateTime.Now); // sıralı işle
                licences.Add(new CrmLicenceInfo
                {
                    LicenceId = licence.Id,
                    Name = licence.Name,
                    Description = licence.Description,
                    Code = licence.Code,
                    MemberPrice = price.MemberPrice,
                    DistributorPrice = price.DistributorPrice,
                    PeriodeDay = licence.PeriodeDay,
                    ValidityMountCount = licence.ValidityMountCount,
                    LicenceGroupId = licence.LicenceGroupId
                });
            }
            list.Add(new GetLicenceListQueryResponse
            {
                Name = group.Name,
                ColorCode = group.ColorCode,
                licences = licences
            });
        }
        return DataResult<List<GetLicenceListQueryResponse>>.Succeed(list, "işlem başarılı", list.Count());
    }
}