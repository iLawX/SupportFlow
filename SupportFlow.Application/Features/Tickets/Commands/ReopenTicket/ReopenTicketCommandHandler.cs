using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.ReopenTicket;

public sealed class ReopenTicketCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<ReopenTicketCommand>
{
    public async Task<Result> Handle(ReopenTicketCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .Where(u => u.Id == currentUser.UserId)
            .Select(u => new { u.Id, u.Role, u.IsActive })
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        if (user.Role is not (UserRole.Requester or UserRole.Admin))
            return AuthorizationErrors.Forbidden;

        var ticket = await context.Tickets
            .Where(t => t.Id == request.TicketId)
            .Where(t => t.RequesterId == user.Id || user.Role == UserRole.Admin)
            .FirstOrDefaultAsync(cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        var reopenResult = ticket.Reopen(user.Id, request.Body);

        if (reopenResult.IsFailure)
            return reopenResult;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}