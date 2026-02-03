using Application.ResultPattern;
using MediatR;

namespace Application.Features.MemberFeature.GetMemberList;

public sealed record GetMemberListQuery(bool OnlyActive) : IRequest<DataResult<List<GetMemberListQueryResponse>>>;
