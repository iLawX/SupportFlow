using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Application.Features.Authentication.Common;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.ChangeTicketPriority;

public sealed class ChangeTicketPriorityCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<ChangeTicketPriorityCommand>
{
    public async Task<Result> Handle(ChangeTicketPriorityCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        var canViewAllTickets = user.Role is UserRole.Admin or UserRole.Agent;

        // Requesters can only view their own tickets.
        var ticket = await context.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId && (canViewAllTickets || t.RequesterId == user.Id), cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        var isAssigneeOrAdmin = user.Id == ticket.AssigneeId || user.Role == UserRole.Admin;

        // Only the assigned agent or an admin can change priority.
        if (!isAssigneeOrAdmin)
            return AuthorizationErrors.Forbidden;

        var result = ticket.ChangePriority(user.Id, request.NewPriority);

        if (result.IsFailure)
            return result;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}