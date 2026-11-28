using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportFlow.Application.Features.Tickets.Commands.CreateTicket;

namespace SupportFlow.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController(ISender sender) : ApiController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTicketCommand command)
        {
            var result = await sender.Send(command);

            return result.Match(value => CreatedAtAction(nameof(Create), new { id = value.Id }, value), Problem);
        }
    }
}