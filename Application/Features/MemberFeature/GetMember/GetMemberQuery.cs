using Application.ResultPattern;
using MediatR;

namespace Application.Features.MemberFeature.GetMember;

public sealed record GetMemberQuery(int MemberId) : IRequest<DataResult<GetMemberQueryResponse>>;
