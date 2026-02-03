using Application.ResultPattern;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.LicenceFeature.GetMemberLicenceList;

public class GetMemberLicenceListQueryHandler(ILicenceKeyDal licenceKeyDal , ILicenceDal licenceDal) : IRequestHandler<GetMemberLicenceListQuery, DataResult<List<GetMemberLicenceListQueryResponse>>>
{
    public async Task<DataResult<List<GetMemberLicenceListQueryResponse>>> Handle(GetMemberLicenceListQuery request, CancellationToken cancellationToken)
    {
        List<LicenceKey> keys = await licenceKeyDal.GetWhere(x=>x.MemberId == request.MemberId && x.IsActivated == true && x.ExpireDeadline >= DateTime.Now);
        var licenceIds = keys.Select(k => k.LicenceId).Distinct().ToList();

        List<Licence> licences = await licenceDal.GetWhere(x => licenceIds.Contains(x.Id));
        var response = (from key in keys
                        join licence in licences on key.LicenceId equals licence.Id
                        select new GetMemberLicenceListQueryResponse
                        {
                            LicenceCode = licence.Code,
                            Name = licence.Name,
                            ExpirationDate =  key.ExpireDeadline,
                        }).ToList();
        return DataResult<List<GetMemberLicenceListQueryResponse>>.Succeed(response, "işlem başarılı", response.Count());
    }
}
