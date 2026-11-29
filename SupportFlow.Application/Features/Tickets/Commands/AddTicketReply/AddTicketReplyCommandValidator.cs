using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Commands.AddTicketReply;

public sealed class AddTicketReplyCommandValidator : AbstractValidator<AddTicketReplyCommand>
{
    public AddTicketReplyCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0).WithMessage("Ticket ID must be greater than 0.");

        RuleFor(x => x.Body)
            .NotEmpty().WithMessage("Reply body must not be empty.")
            .MaximumLength(2000).WithMessage("Reply body must not exceed 2000 characters.");
    }
}