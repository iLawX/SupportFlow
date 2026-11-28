using FluentValidation;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.CreateTicket;

public sealed class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan((byte)0)
            .WithMessage("Category ID must be greater than 0.");

        RuleFor(x => x.Subject)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Subject is required.")
            .MaximumLength(Ticket.MaxSubjectLength).WithMessage($"Subject must not exceed {Ticket.MaxSubjectLength} characters.");

        RuleFor(x => x.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(Ticket.MaxDescriptionLength).WithMessage($"Description must not exceed {Ticket.MaxDescriptionLength} characters.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Ticket priority is invalid.");
    }
}