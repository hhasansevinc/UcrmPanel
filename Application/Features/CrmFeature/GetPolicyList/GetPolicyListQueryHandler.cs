using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.CrmFeature.GetPolicyList;

public class GetPolicyListQueryHandler(ICrmPolicyTextDal crmPolicyTextDal) : IRequestHandler<GetPolicyListQuery, DataResult<List<GetPolicyListQueryResponse>>>
{
    public async Task<DataResult<List<GetPolicyListQueryResponse>>> Handle(GetPolicyListQuery request, CancellationToken cancellationToken)
    {
        var result = await crmPolicyTextDal.GetWhere(x => x.Status == true);
        List<GetPolicyListQueryResponse> response = result.Adapt<List<GetPolicyListQueryResponse>>();
        return DataResult<List<GetPolicyListQueryResponse>>.Succeed(response);

    }
}
