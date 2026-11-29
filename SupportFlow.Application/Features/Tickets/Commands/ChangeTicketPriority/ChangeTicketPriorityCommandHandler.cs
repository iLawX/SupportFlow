using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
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

        if (user.Role is not (UserRole.Admin or UserRole.Agent))
            return AuthorizationErrors.Forbidden;

        var ticket = await context.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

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