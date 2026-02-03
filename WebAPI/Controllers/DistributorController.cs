using Application.Features.DistributorFeature.CreateDistributor;
using Application.Features.DistributorFeature.DistributorGetAll;
using Application.Features.DistributorFeature.GetDistributorInvoiceInfos;
using Application.Features.DistributorFeature.SetDefaultDistributorInvoice;
using Application.Features.DistributorFeature.SetDistributorInvoiceInfo;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;


public class DistributorController(ISender sender) : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateDistributorCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

    [HttpGet]
    public async Task<IActionResult> GetList(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new DistributorGetAllQuery(), cancellationToken));
    
    [HttpPost]
    public async Task<IActionResult> GetInfoiceInfoList(int DistributorId, CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetDistributorInvoiceInfosQuery(DistributorId), cancellationToken));
    
    [HttpPost]
    public async Task<IActionResult> SetInvoiceInfo(SetDistributorInvoiceInfoCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    
    [HttpPost]
    public async Task<IActionResult> SetDefaultInvoice(int invoiceId, CancellationToken cancellationToken) => CreateResponse(await sender.Send(new SetDefaultDistributorInvoiceCommand(InvoiceId : invoiceId), cancellationToken));

}
