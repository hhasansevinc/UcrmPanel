using Application.Features.AnnouncmentFeature.AddAnnouncment;
using Application.Features.AnnouncmentFeature.GetAllAnnouncment;
using Application.Features.AnnouncmentFeature.GetAnnouncmentListForCrm;
using Application.Features.AnnouncmentFeature.UpdateAnnouncment;
using Application.Features.TicketFeature.ResponsesTicket;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class AnnouncementController(ISender sender) : BaseApiController
{
    
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetListForCrm(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new AnnouncmentListForCrmQuery(), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Add(AddAnnouncmentCommand command,CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetAllAnnouncmentQuery(), cancellationToken));
   
    [HttpPut]
    public async Task<IActionResult> Responses(ResponsesTicketCommand command ,CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
}
