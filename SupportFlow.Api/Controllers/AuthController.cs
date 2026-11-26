using MediatR;
using Microsoft.AspNetCore.Mvc;
using SupportFlow.Application.Features.Authentication.Commands.Register;

namespace SupportFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(ISender sender) : ApiController
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await sender.Send(command);

            return result.Match(value => Ok(value), Problem);
        }
    }
}