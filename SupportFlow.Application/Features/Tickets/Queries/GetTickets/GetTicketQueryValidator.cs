using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTickets;

public sealed class GetTicketQueryValidator : AbstractValidator<GetTicketQuery>
{
    public GetTicketQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("Page number must be greater than 0.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("Page size must be greater than 0.")
            .LessThanOrEqualTo(100).WithMessage("Page size must be less than or equal to 100.");

        RuleFor(x => x.Subject)
            .MaximumLength(160).WithMessage("Subject must be less than or equal to 160 characters.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid status value.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Invalid priority value.");

        RuleFor(x => x.AssigneeName)
            .MaximumLength(100).WithMessage("Assignee name must be less than or equal to 100 characters.");
    }
}