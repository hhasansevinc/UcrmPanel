using Application.ResultPattern;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.TicketFeature.GetMemberUserTicketList
{
    public class GetMemberUserTicketListQueryHandler(ITicketDal ticketDal) : IRequestHandler<GetMemberUserTicketListQuery, DataResult<List<GetMemberUserTicketListQueryResponse>>>
    {
        public async Task<DataResult<List<GetMemberUserTicketListQueryResponse>>> Handle(GetMemberUserTicketListQuery request, CancellationToken cancellationToken)
        {
            List<Ticket> ticketList = await ticketDal.GetWhere(x => x.UserId == request.UserId && x.MemberId == request.MemberId);
            List<GetMemberUserTicketListQueryResponse> response = ticketList.Adapt<List<GetMemberUserTicketListQueryResponse>>();
            return DataResult<List<GetMemberUserTicketListQueryResponse>>.Succeed(response);
        }
    }


}
