using Application.ResultPattern;
using MediatR;

namespace Application.Features.MemberFeature.GetMemberInvoiceInfos;

public sealed record GetMemberInvoiceInfosQuery(int MemberId):IRequest<DataResult<List<GetMemberInvoiceInfosQueryResponse>>>;
