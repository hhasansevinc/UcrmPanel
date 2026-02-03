using Application.ResultPattern;
using Domain.Dtos;
using Domain.RepositoriesDp;
using Mapster;
using MediatR;

namespace Application.Features.MemberFeature.GetMemberPaymentHistory;

public class GetMemberPaymentHistoryQueryHandler(IDpLicenceSaleDal dpLicenceSaleDal) : IRequestHandler<GetMemberPaymentHistoryQuery, DataResult<List<GetMemberPaymentHistoryQueryResponse>>>
{
    public async Task<DataResult<List<GetMemberPaymentHistoryQueryResponse>>> Handle(GetMemberPaymentHistoryQuery request, CancellationToken cancellationToken)
    {
        List<MemberLicenceSaleDto> saleHistory = await dpLicenceSaleDal.GetPaymentHistoryForMember(request.MemberId);
        List<GetMemberPaymentHistoryQueryResponse> response = saleHistory.Adapt<List<GetMemberPaymentHistoryQueryResponse>>();
        return DataResult<List<GetMemberPaymentHistoryQueryResponse>>.Succeed(response);
    }
}
