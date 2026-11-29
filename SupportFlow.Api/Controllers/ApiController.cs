using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Api.Controllers
{
    [ApiController]
    public abstract class ApiController : ControllerBase
    {
        public ActionResult Problem(Error error)
        {
            int statusCode = error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            if (statusCode == StatusCodes.Status401Unauthorized)
            {
                Response.Headers[HeaderNames.WWWAuthenticate] = "Bearer";
            }

            return Problem(
                detail: error.Description,
                statusCode: statusCode,
                title: error.Type.ToString(),
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = error.Code
                });
        }
    }
}