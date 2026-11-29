using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.AddTicketNote;

public sealed class AddTicketNoteCommandHandler(IApplicationDbContext context, ICurrentUser currentUser) : ICommandHandler<AddTicketNoteCommand>
{
    public async Task<Result> Handle(AddTicketNoteCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        if (user.Role is not (UserRole.Agent or UserRole.Admin))
            return AuthorizationErrors.Forbidden;

        var ticket = await context.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;
        
        if (user.Role == UserRole.Agent && ticket.AssigneeId != user.Id)
            return AuthorizationErrors.Forbidden;

        var addNoteResult = ticket.AddNote(user.Id, request.Body);

        if (addNoteResult.IsFailure)
            return addNoteResult;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}