using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.MemberFeature.GetMemberInvoiceInfos;

public sealed class GetMemberInvoiceInfosQueryHandler(IInvoiceInfoDal distributorInvoiceInfoDal) : IRequestHandler<GetMemberInvoiceInfosQuery, DataResult<List<GetMemberInvoiceInfosQueryResponse>>>
{
    public async Task<DataResult<List<GetMemberInvoiceInfosQueryResponse>>> Handle(GetMemberInvoiceInfosQuery request, CancellationToken cancellationToken)
    {
        var result = await distributorInvoiceInfoDal.GetWhere(x => x.MemberId == request.MemberId);
        List<GetMemberInvoiceInfosQueryResponse> respons = result.Adapt<List<GetMemberInvoiceInfosQueryResponse>>();
        return DataResult<List<GetMemberInvoiceInfosQueryResponse>>.Succeed(respons, "İşlem başarılı", respons.Count());
    }
}
