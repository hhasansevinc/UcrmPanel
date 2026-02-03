using Application.ResultPattern;
using MediatR;

namespace Application.Features.TicketFeature.GetMemberUserTicketList;

public sealed record GetMemberUserTicketListQuery(int UserId, int MemberId) : IRequest<DataResult<List<GetMemberUserTicketListQueryResponse>>>;
