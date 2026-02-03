using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.TicketFeature.CreateTicket;

public class CreateTicketCommandHandler(ITicketDal ticketDal, IUnitOfWork unitOfWork) : IRequestHandler<CreateTicketCommand, Result>
{
    public async Task<Result> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        Ticket ticket = request.Adapt<Ticket>();
        await ticketDal.AddAsync(ticket);
        int saveResult = await unitOfWork.SaveChangesAsync();
        if (saveResult == 0) return Result.Failure();
        return Result.Succeed();
    }
}
