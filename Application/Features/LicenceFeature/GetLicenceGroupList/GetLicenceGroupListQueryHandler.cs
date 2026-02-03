using Application.ResultPattern;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.LicenceFeature.GetLicenceGroupList;

public class GetLicenceGroupListQueryHandler(ILicenceGroupDal licenceGroupDal) : IRequestHandler<GetLicenceGroupListQuery, DataResult<List<GetLicenceGroupListQueryResponse>>>
{
    public async Task<DataResult<List<GetLicenceGroupListQueryResponse>>> Handle(GetLicenceGroupListQuery request, CancellationToken cancellationToken)
    {
        List<LicenceGroup> result = await licenceGroupDal.GetWhere(x => x.Status == false);
        List<GetLicenceGroupListQueryResponse> responses = result.Adapt<List<GetLicenceGroupListQueryResponse>>();

        return DataResult<List<GetLicenceGroupListQueryResponse>>.Succeed(responses);
    }
}
