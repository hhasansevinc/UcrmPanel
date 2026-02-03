using System.Web;
using Application.Features.PaymentFeature.CheckPaymentStatus;
using Application.Features.PaymentFeature.PaymentConfirmation;
using Application.Features.PaymentFeature.ProcessThreeDSuccess;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    public class PaymentController(ISender sender) : BaseApiController
    {
        [HttpPost]
        public async Task<IActionResult> MakeConfirmation(PaymentConfirmationCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

        [HttpPost]
        public async Task<IActionResult> CheckPayment(CheckPaymentStatusCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ProcessThreeDResult(CancellationToken cancellationToken)
        {
            var authEncoded = Request.Form["AuthenticationResponse"];
            var decodedXml = HttpUtility.UrlDecode(authEncoded);
            var command = new ProcessThreeDSuccessCommand(decodedXml);
            var result = await sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
