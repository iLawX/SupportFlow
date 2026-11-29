using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Commands.AddTicketNote;

public sealed class AddTicketNoteCommandValidator : AbstractValidator<AddTicketNoteCommand>
{
    public AddTicketNoteCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0).WithMessage("Ticket ID must be greater than 0.");

        RuleFor(x => x.Body)
            .NotEmpty().WithMessage("Note body must not be empty.")
            .MaximumLength(2000).WithMessage("Note body must not exceed 2000 characters.");
    }
}