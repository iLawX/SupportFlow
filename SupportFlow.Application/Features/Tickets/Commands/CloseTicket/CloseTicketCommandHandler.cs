using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.CloseTicket;

public sealed class CloseTicketCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<CloseTicketCommand>
{
    public async Task<Result> Handle(CloseTicketCommand request, CancellationToken cancellationToken)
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

        var closeResult = ticket.Close(user.Id);

        if (closeResult.IsFailure)
            return closeResult;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}