using Application.Features.AgentFeature.AgentGetAll;
using Application.Features.AgentFeature.AgentProcessError;
using Application.Features.AgentFeature.CreateAgent;
using Application.Features.AgentFeature.DownloadAgent;
using Application.Features.AgentFeature.SetCurrentAgent;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class AgentController(ISender sender) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetList(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new AgentGetAllQuery(), cancellationToken));
    [HttpPost]
    public async Task<IActionResult> Create(CreateAgentCommand createAgentCommand, CancellationToken cancellationToken) => CreateResponse(await sender.Send(createAgentCommand, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> Download(DownloadAgentCommand downloadAgentCommand, CancellationToken cancellationToken) => CreateFileResponse(await sender.Send(downloadAgentCommand, cancellationToken) , "application/zip");
    [HttpPost]
    public async Task<IActionResult> ExceptionSave(AgentProcessErrorCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> SetCurrentAgent(SetCurrentAgentCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
}
