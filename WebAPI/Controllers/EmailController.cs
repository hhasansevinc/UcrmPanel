using Application.Features.EmailFeature.GetMailInbox;
using Application.Features.EmailFeature.SendEmail;
using Application.Features.EmailFeature.SetEmailParameter;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;


public class EmailController(ISender sender) : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Send(SendEmailCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    
    [HttpPost]
    public async Task<IActionResult> GetMailBox(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetMailboxQuery(), cancellationToken));
    
    [HttpPost]
    public async Task<IActionResult> SetParameter(SetEmailParameterCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

}
