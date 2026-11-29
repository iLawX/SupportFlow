using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.AssignTicket;

public sealed class AssignTicketCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<AssignTicketCommand>
{
    public async Task<Result> Handle(AssignTicketCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        if (user.Role is not UserRole.Admin)
            return AuthorizationErrors.Forbidden;

        var ticket = await context.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        var assignee = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.AssigneeId, cancellationToken);
        
        if (assignee is null || assignee.Role != UserRole.Agent)
            return TicketErrors.AssigneeNotFound;

        if (!assignee.IsActive)
            return TicketErrors.AssigneeInactive;

        var assignResult = ticket.Assign(user.Id, request.AssigneeId);

        if (assignResult.IsFailure)
            return assignResult;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}