using Application.ResultPattern;
using MediatR;

namespace Application.Features.MemberFeature.GetMemberPaymentHistory;

public sealed record GetMemberPaymentHistoryQuery(int MemberId) : IRequest<DataResult<List<GetMemberPaymentHistoryQueryResponse>>>;
