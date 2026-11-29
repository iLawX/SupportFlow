using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.AddTicketReply;

public sealed class AddTicketReplyCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<AddTicketReplyCommand>
{
    public async Task<Result> Handle(AddTicketReplyCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        var canViewAllTickets = user.Role is UserRole.Agent or UserRole.Admin;

        var ticket = await context.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId && (t.RequesterId == user.Id || canViewAllTickets), cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        if (user.Role == UserRole.Agent && (ticket.AssigneeId != user.Id || ticket.Status is TicketStatus.Open))
            return AuthorizationErrors.Forbidden;

        var addReplyResult = ticket.AddReply(user.Id, request.Body);

        if (addReplyResult.IsFailure)
            return addReplyResult;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}