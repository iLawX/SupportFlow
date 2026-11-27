using MediatR;
using Microsoft.AspNetCore.Mvc;
using SupportFlow.Application.Features.Authentication.Commands.Login;
using SupportFlow.Application.Features.Authentication.Commands.Logout;
using SupportFlow.Application.Features.Authentication.Commands.Refresh;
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

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await sender.Send(command);

            return result.Match(Ok, Problem);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshCommand command)
        {
            var result = await sender.Send(command);

            return result.Match(Ok, Problem);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutCommand command)
        {
            var result = await sender.Send(command);

            return result.Match(NoContent, Problem);
        }
    }
}