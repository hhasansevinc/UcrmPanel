using Application.ResultPattern;
using MediatR;

namespace Application.Features.TicketFeature.ResponsesTicket;

public sealed record ResponsesTicketCommand(int Id ,string InteractionNotes ,bool IsClosed) :IRequest<Result>;
