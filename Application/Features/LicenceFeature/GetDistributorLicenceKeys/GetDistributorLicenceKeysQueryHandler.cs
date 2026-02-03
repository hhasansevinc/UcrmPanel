using Application.ResultPattern;
using Domain.Dtos.LicenceDtos;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.LicenceFeature.GetDistributorLicenceKeys;

public class GetDistributorLicenceKeysQueryHandler(ILicenceKeyDal licenceKeyDal) : IRequestHandler<GetDistributorLicenceKeysQuery, DataResult<List<GetDistributorLicenceKeysQueryResponse>>>
{
    public async Task<DataResult<List<GetDistributorLicenceKeysQueryResponse>>> Handle(GetDistributorLicenceKeysQuery request, CancellationToken cancellationToken)
    {
        List<DistributorLicence> result = await licenceKeyDal.GetDistributorLicenceList(request.onlyActiveKey, request.DistributorId);
        List<GetDistributorLicenceKeysQueryResponse> response = result.Adapt<List<GetDistributorLicenceKeysQueryResponse>>();
        return DataResult<List<GetDistributorLicenceKeysQueryResponse>>.Succeed(response);
    }
}
