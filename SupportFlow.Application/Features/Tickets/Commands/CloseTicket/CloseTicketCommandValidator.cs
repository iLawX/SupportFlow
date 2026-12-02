using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Commands.CloseTicket;

public sealed class CloseTicketCommandValidator : AbstractValidator<CloseTicketCommand>
{
    public CloseTicketCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0).WithMessage("Ticket ID must be greater than 0.");
    }
}