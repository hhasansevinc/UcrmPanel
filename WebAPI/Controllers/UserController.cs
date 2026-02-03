using Application.Features.MottoFeature.GetMotto;
using Application.Features.UserFeature.GetUserList;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{

    public class UserController(ISender sender) : BaseApiController
    {

        [HttpGet]
        public async Task<IActionResult> UserList(CancellationToken cancellationToken) => CreateResponse(await sender.Send(new GetUserListQuery(), cancellationToken));
    }
}
