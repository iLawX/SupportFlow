using FluentValidation;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTicketById;

public sealed class GetTicketByIdQueryValidator : AbstractValidator<GetTicketByIdQuery>
{
    public GetTicketByIdQueryValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0).WithMessage("Ticket ID must be greater than 0.");
    }
}