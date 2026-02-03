using Application.ResultPattern;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    [Authorize]
    public class BaseApiController : ControllerBase
    {
        protected IActionResult CreateResponse<T>(DataResult<T> result)
        {
            return StatusCode((int)result.StatusCode, result);
        }

        protected IActionResult CreateResponse(Result result)
        {
            return StatusCode((int)result.StatusCode, result);
        }
        protected IActionResult CreateFileResponse<T>(DataResult<T> result, string contentType)
        {
            if (!result.Success)
                return BadRequest(result);

            if (result.Data is not byte[] data)
                return BadRequest(result);

            return File(data, contentType, result.Message);
        }
    }
}
