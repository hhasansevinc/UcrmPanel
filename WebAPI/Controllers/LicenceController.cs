using Application.Features.LicenceFeature.CreateLicence;
using Application.Features.LicenceFeature.GenerateLicenceKey;
using Application.Features.LicenceFeature.GetDistributorLicenceKeys;
using Application.Features.LicenceFeature.GetLicenceGroupList;
using Application.Features.LicenceFeature.GetLicenceList;
using Application.Features.LicenceFeature.GetMemberLicenceList;
using Application.Features.LicenceFeature.LicenceActivation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    public class LicenceController(ISender sender) : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetList(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetLicenceListQuery(), cancellationToken));
        
        [HttpGet]
        public async Task<IActionResult> GetMemberLicenceList(int MemberId ,CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetMemberLicenceListQuery(MemberId), cancellationToken));

        [HttpGet]
        public async Task<IActionResult> GetLicenceGroupList(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetLicenceGroupListQuery(), cancellationToken));

        [HttpPost]
        public async Task<IActionResult> Activation(LicenceActivationCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
        
        [HttpPost]
        public async Task<IActionResult> GetDistributorLicenceKey(GetDistributorLicenceKeysQuery query, CancellationToken cancellationToken) => CreateResponse(await sender.Send(query, cancellationToken));
        
        [HttpPost]
        public async Task<IActionResult> GenerateKey(GenerateLicenceKeyCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

        [HttpPost]
        public async Task<IActionResult> Create(CreateLicenceCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

        

    }
}

