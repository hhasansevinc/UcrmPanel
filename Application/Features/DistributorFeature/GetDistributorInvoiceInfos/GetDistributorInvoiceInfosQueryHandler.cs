using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.DistributorFeature.GetDistributorInvoiceInfos;

public sealed class GetDistributorInvoiceInfosQueryHandler(
    IInvoiceInfoDal distributorInvoiceInfoDal) : IRequestHandler<GetDistributorInvoiceInfosQuery, DataResult<List<GetDistributorInvoiceInfosQueryResponse>>>
{
    public async Task<DataResult<List<GetDistributorInvoiceInfosQueryResponse>>> Handle(GetDistributorInvoiceInfosQuery request, CancellationToken cancellationToken)
    {
        var result = await distributorInvoiceInfoDal.GetWhere(x => x.DistributorId == request.DistributorId);
        List<GetDistributorInvoiceInfosQueryResponse> respons = result.Adapt<List<GetDistributorInvoiceInfosQueryResponse>>();
        return DataResult<List<GetDistributorInvoiceInfosQueryResponse>>.Succeed(respons, "İşlem başarılı", respons.Count());
    }
}
