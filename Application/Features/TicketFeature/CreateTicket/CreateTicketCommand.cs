using Application.ResultPattern;
using MediatR;

namespace Application.Features.TicketFeature.CreateTicket;

public sealed record CreateTicketCommand(
                                        int UserId,
                                        string Title,
                                        string Description,
                                        string ContactInfo,
                                        string UserName,
                                        string MemberId) : IRequest<Result>;
