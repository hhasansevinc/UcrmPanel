using Application.Features.CrmFeature.GetPolicyDetail;
using Application.Features.CrmFeature.GetPolicyList;
using Application.Features.CrmFeature.LoginCrm;
using Application.Features.FileFeature.InsertFile;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebAPI.Controllers
{
    public class SystemController(ISender sender) : BaseApiController
    {
        [HttpPost]
        public async Task<IActionResult> GetPolicyList(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetPolicyListQuery(), cancellationToken));

        [HttpPost]
        public async Task<IActionResult> GetPolicy(GetPolicyDetailQuery query, CancellationToken cancellationToken) => CreateResponse(await sender.Send(query, cancellationToken));
       
        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file, CancellationToken cancellationToken)
        {
            try
            {
                InsertFileCommand insertFileCommand = new InsertFileCommand
                {
                    file = file
                };
                var response = await sender.Send(insertFileCommand, cancellationToken);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest($"Sunucu hatası: {ex.Message}");
            }
        }
    }
}
