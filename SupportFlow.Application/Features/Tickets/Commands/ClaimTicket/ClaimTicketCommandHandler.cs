using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.ClaimTicket;

public sealed class ClaimTicketCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<ClaimTicketCommand>
{
    public async Task<Result> Handle(ClaimTicketCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        if (user.Role is not UserRole.Agent)
            return AuthorizationErrors.Forbidden;

        var ticket = await context.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        var claimResult = ticket.Claim(user.Id);

        if (claimResult.IsFailure)
            return claimResult;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}