using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Commands.AssignTicket;

public sealed class AssignTicketCommandValidator : AbstractValidator<AssignTicketCommand>
{
    public AssignTicketCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0)
            .WithMessage("TicketId must be greater than 0.");

        RuleFor(x => x.AssigneeId)
            .GreaterThan(0)
            .WithMessage("AssigneeId must be greater than 0.");
    }
}