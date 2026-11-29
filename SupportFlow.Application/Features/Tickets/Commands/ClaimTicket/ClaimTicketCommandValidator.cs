using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Commands.ClaimTicket;

public sealed class ClaimTicketCommandValidator : AbstractValidator<ClaimTicketCommand>
{
    public ClaimTicketCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0)
            .WithMessage("Ticket ID must be greater than 0.");
    }
}