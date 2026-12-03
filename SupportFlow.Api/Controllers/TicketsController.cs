using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportFlow.Api.Contracts.Tickets.Requests;
using SupportFlow.Application.Features.Tickets.Commands.AddTicketNote;
using SupportFlow.Application.Features.Tickets.Commands.AddTicketReply;
using SupportFlow.Application.Features.Tickets.Commands.AssignTicket;
using SupportFlow.Application.Features.Tickets.Commands.ChangeTicketPriority;
using SupportFlow.Application.Features.Tickets.Commands.ClaimTicket;
using SupportFlow.Application.Features.Tickets.Commands.CloseTicket;
using SupportFlow.Application.Features.Tickets.Commands.CreateTicket;
using SupportFlow.Application.Features.Tickets.Commands.ReopenTicket;
using SupportFlow.Application.Features.Tickets.Commands.ResolveTicket;
using SupportFlow.Application.Features.Tickets.Queries.GetTicketById;
using SupportFlow.Application.Features.Tickets.Queries.GetTickets;

namespace SupportFlow.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController(ISender sender) : ApiController
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetTicketQuery query, CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            return result.Match(Ok, Problem);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetTicketByIdQuery(id), cancellationToken);

            return result.Match(Ok, Problem);
        }

        [Authorize(Roles = "Requester")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTicketCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);

            return result.Match(
                value => CreatedAtAction(nameof(GetById), new { id = value.Id }, value),
                Problem);
        }

        [Authorize(Roles = "Agent")]
        [HttpPost("{id:int:min(1)}/claim")]
        public async Task<IActionResult> Claim([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new ClaimTicketCommand(id), cancellationToken);

            return result.Match(NoContent, Problem);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int:min(1)}/assignee")]
        public async Task<IActionResult> Assign([FromRoute] int id, [FromBody] AssignTicketRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new AssignTicketCommand(id, request.AssigneeId), cancellationToken);

            return result.Match(NoContent, Problem);
        }

        [Authorize(Roles = "Admin,Agent")]
        [HttpPut("{id:int:min(1)}/priority")]
        public async Task<IActionResult> ChangePriority([FromRoute] int id, [FromBody] ChangeTicketPriorityRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new ChangeTicketPriorityCommand(id, request.NewPriority), cancellationToken);

            return result.Match(NoContent, Problem);
        }

        [HttpPost("{id:int:min(1)}/replies")]
        public async Task<IActionResult> AddReply([FromRoute] int id, [FromBody] AddTicketReplyRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new AddTicketReplyCommand(id, request.Body), cancellationToken);

            return result.Match(NoContent, Problem);
        }

        [Authorize(Roles = "Admin,Agent")]
        [HttpPost("{id:int:min(1)}/notes")]
        public async Task<IActionResult> AddNote([FromRoute] int id, [FromBody] AddTicketReplyRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new AddTicketNoteCommand(id, request.Body), cancellationToken);

            return result.Match(NoContent, Problem);
        }

        [Authorize(Roles = "Admin,Agent")]
        [HttpPost("{id:int:min(1)}/resolve")]
        public async Task<IActionResult> Resolve([FromRoute] int id, [FromBody] ResolveTicketRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new ResolveTicketCommand(id, request.Body), cancellationToken);

            return result.Match(NoContent, Problem);
        }

        [Authorize(Roles = "Requester,Admin")]
        [HttpPost("{id:int:min(1)}/reopen")]
        public async Task<IActionResult> Reopen([FromRoute] int id, [FromBody] ReopenTicketRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new ReopenTicketCommand(id, request.Body), cancellationToken);

            return result.Match(NoContent, Problem);
        }

        [Authorize(Roles = "Requester,Admin")]
        [HttpPost("{id:int:min(1)}/close")]
        public async Task<IActionResult> Close([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new CloseTicketCommand(id), cancellationToken);

            return result.Match(NoContent, Problem);
        }
    }
}