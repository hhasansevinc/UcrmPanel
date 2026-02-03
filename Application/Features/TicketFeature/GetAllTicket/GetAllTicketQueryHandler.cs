using Application.ResultPattern;
using Domain.Repositories;
using MediatR;

namespace Application.Features.TicketFeature.GetAllTicket;

public class GetAllTicketQueryHandler(ITicketDal ticketDal) : IRequestHandler<GetAllTicketQuery, DataResult<List<GetAllTicketQueryResponse>>>
{
    public async Task<DataResult<List<GetAllTicketQueryResponse>>> Handle(GetAllTicketQuery request, CancellationToken cancellationToken)
    {
        var result = await ticketDal.GetAllWithMemberAndDistributor();
        List<GetAllTicketQueryResponse> respons = result.Select(ticket => new GetAllTicketQueryResponse
        {
            Id = ticket.Id,
            MemberId = ticket.MemberId,
            MemberNumber = ticket.Member.MemberNumber,
            MemberName = ticket.Member.FirmName,
            UserName = ticket.UserName,
            ContactInfo = ticket.ContactInfo,
            Title = ticket.Title,
            IsAnswered = ticket.IsAnswered,
            CreatedDate = ticket.CreateAt,
            DistributorId = ticket.Member.CreatedDistributor.Id,
            DistributorName = ticket.Member.CreatedDistributor.Name,
            InteractionNotes = ticket.InteractionNotes,
            Status = ticket.Status,
        }).ToList();


        return DataResult<List<GetAllTicketQueryResponse>>.Succeed(respons, "işlem başarılı", respons.Count());
    }
}
