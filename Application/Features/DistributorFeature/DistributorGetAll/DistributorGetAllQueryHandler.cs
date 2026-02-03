using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.DistributorFeature.DistributorGetAll;

public class DistributorGetAllQueryHandler(IDistributorDal distributorDal) : IRequestHandler<DistributorGetAllQuery, DataResult<List<DistributorGetAllQueryResponse>>>
{
    public async Task<DataResult<List<DistributorGetAllQueryResponse>>> Handle(DistributorGetAllQuery request, CancellationToken cancellationToken)
    {
        var result = await distributorDal.GetWhere(x => x.Status == true);
        List<DistributorGetAllQueryResponse> response = result.Adapt<List<DistributorGetAllQueryResponse>>();
        return DataResult<List<DistributorGetAllQueryResponse>>.Succeed(response, "işlem başarılı", response.Count());
    }
}
