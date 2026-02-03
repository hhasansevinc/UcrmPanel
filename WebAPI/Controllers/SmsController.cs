using Application.Features.SmsFeature.GetRemainingCreditCount;
using Application.Features.SmsFeature.GetSmsHistory;
using Application.Features.SmsFeature.SendSms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class SmsController(ISender sender) : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Send(SendSmsCommand command , CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    [HttpGet]
    public async Task<IActionResult> GetHistory(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetSmsHistoryQuery(), cancellationToken));
    [HttpGet]
    public async Task<IActionResult> GetRemainingCount(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetRemainingCreditCountQuery(), cancellationToken));
}

