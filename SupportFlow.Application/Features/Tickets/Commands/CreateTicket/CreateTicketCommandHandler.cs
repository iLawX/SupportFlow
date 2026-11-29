using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Categories;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.CreateTicket;

public sealed class CreateTicketCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<CreateTicketCommand, Ticket>
{
    public async Task<Result<Ticket>> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        if (user.Role is not UserRole.Requester)
            return AuthorizationErrors.Forbidden;

        var categoryExists = await context.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
            return CategoryErrors.NotFound;

        var ticketResult = Ticket.Create(currentUser.UserId, request.CategoryId, request.Subject, request.Description, request.Priority);

        if (ticketResult.IsFailure)
            return ticketResult;

        var ticket = ticketResult.Value;

        context.Tickets.Add(ticket);

        await context.SaveChangesAsync(cancellationToken);

        return ticket;
    }
}