using Application.Features.AuthFeature.Login;
using Application.Features.AuthFeature.Register;
using Application.Features.CrmFeature.ChangeCrmPassword;
using Application.Features.CrmFeature.ForgotCrmPassword;
using Application.Features.CrmFeature.LoginCrm;
using Application.Features.MottoFeature.GetMotto;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class AuthController(ISender sender) : BaseApiController
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> LoginCrm(LoginCrmCommmand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
   
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreateCrmPassword(CreateCrmPasswordCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Register(RegisterCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));


    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetMotto(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetMottoQuery(), cancellationToken));

    [HttpGet]
    public IActionResult GetIpAdress()
    {
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        return Ok(new { IpAddress = ipAddress });
    }

}
