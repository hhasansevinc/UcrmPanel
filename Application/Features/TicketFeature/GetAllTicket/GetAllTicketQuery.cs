using System.Collections.Generic;
using Application.ResultPattern;
using MediatR;

namespace Application.Features.TicketFeature.GetAllTicket;

public sealed record GetAllTicketQuery() : IRequest<DataResult<List<GetAllTicketQueryResponse>>>;
