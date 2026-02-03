using Application.Features.TicketFeature.CreateTicket;
using Application.Features.TicketFeature.GetAllTicket;
using Application.Features.TicketFeature.GetMemberUserTicketList;
using Application.Features.TicketFeature.ResponsesTicket;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class TicketController(ISender sender) : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> GetListByMemberUser(GetMemberUserTicketListQuery query, CancellationToken cancellationToken) => CreateResponse(await sender.Send(query, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> AnswerTicket(ResponsesTicketCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    [HttpGet]
    public async Task<IActionResult> GetAll( CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetAllTicketQuery(), cancellationToken));
    
}
