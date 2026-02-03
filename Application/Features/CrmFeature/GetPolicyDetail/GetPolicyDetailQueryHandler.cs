using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.CrmFeature.GetPolicyDetail;

public class GetPolicyDetailQueryHandler(ICrmPolicyTextDal crmPolicyTextDal) : IRequestHandler<GetPolicyDetailQuery, DataResult<GetPolicyDetailQueryResponse>>
{
    public async Task<DataResult<GetPolicyDetailQueryResponse>> Handle(GetPolicyDetailQuery request, CancellationToken cancellationToken)
    {
        var result = await crmPolicyTextDal.FindAsync(x => x.Id == request.Id);
        GetPolicyDetailQueryResponse response = result.Adapt<GetPolicyDetailQueryResponse>();
        return DataResult<GetPolicyDetailQueryResponse>.Succeed(response);
    }
}
