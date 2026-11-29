using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportFlow.Api.Contracts.Tickets.Requests;
using SupportFlow.Application.Features.Tickets.Commands.ChangeTicketPriority;
using SupportFlow.Application.Features.Tickets.Commands.ClaimTicket;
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

        [HttpPatch("{id:int:min(1)}/priority")]
        [Authorize(Roles = "Admin,Agent")]
        public async Task<IActionResult> ChangePriority([FromRoute] int id, [FromBody] ChangeTicketPriorityRequest request)
        {
            var result = await sender.Send(new ChangeTicketPriorityCommand(id, request.NewPriority));

            return result.Match(NoContent, Problem);
        }

        [Authorize(Roles = "Agent")]
        [HttpPost("{id:int:min(1)}/claim")]
        public async Task<IActionResult> Claim([FromRoute] int id)
        {
            var result = await sender.Send(new ClaimTicketCommand(id));

            return result.Match(NoContent, Problem);
        }
    }
}