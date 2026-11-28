using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Commands.ChangeTicketPriority;

public sealed class ChangeTicketPriorityCommandValidator : AbstractValidator<ChangeTicketPriorityCommand>
{
    public ChangeTicketPriorityCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0).WithMessage("Ticket ID must be greater than 0.");

        RuleFor(x => x.NewPriority)
            .IsInEnum().WithMessage("Ticket priority is invalid.");
    }
}