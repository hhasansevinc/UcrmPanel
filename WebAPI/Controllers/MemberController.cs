using Application.Features.MemberFeature.CreateMember;
using Application.Features.MemberFeature.GetMember;
using Application.Features.MemberFeature.GetMemberInvoiceInfos;
using Application.Features.MemberFeature.GetMemberList;
using Application.Features.MemberFeature.GetMemberPaymentHistory;
using Application.Features.MemberFeature.GetProcedureStatuses;
using Application.Features.MemberFeature.SetMemberInvoiceInfo;
using Application.Features.MemberFeature.WriteStoredProcedure;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class MemberController(ISender sender) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetList(bool OnlyActive, CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetMemberListQuery(OnlyActive), cancellationToken));

    [HttpGet]
    public async Task<IActionResult> GetMember(int MemberId, CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetMemberQuery(MemberId), cancellationToken));

    [HttpGet]
    public async Task<IActionResult> GetInvoiceInfos(int MemberId, CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetMemberInvoiceInfosQuery(MemberId), cancellationToken));
    [HttpPost]
    public async Task<IActionResult> SetInvoiceInfo(SetMemberInvoiceInfoCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

    [HttpGet]
    public async Task<IActionResult> GetMemberPaymentHistory(int MemberId, CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetMemberPaymentHistoryQuery(MemberId), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> CreateMember(CreateMemberCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
   
    [HttpPost]
    public async Task<IActionResult> GetProcedureStatuses(GetProcedureStatusesCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> WriteStoredProcedure(WriteStoredProcedureCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    
}
