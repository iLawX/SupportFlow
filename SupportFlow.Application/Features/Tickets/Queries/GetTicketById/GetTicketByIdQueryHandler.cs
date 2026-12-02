using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTicketById;

public sealed class GetTicketByIdQueryHandler(IApplicationDbContext context, ICurrentUser currentUser) : IQueryHandler<GetTicketByIdQuery, GetTicketByIdResponse>
{
    public async Task<Result<GetTicketByIdResponse>> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        var canViewAllTickets = user.Role is UserRole.Admin or UserRole.Agent;

        var ticket = await context.Tickets
                        .AsSplitQuery()
                        .Where(t => t.Id == request.TicketId)
                        .Where(t => canViewAllTickets || t.RequesterId == user.Id)
                        .Select(t => new GetTicketByIdResponse(
                            t.Id,
                            t.Subject,
                            t.Description,
                            t.Status,
                            t.Priority,
                            t.Requester.DisplayName,
                            t.Assignee != null ? t.Assignee.DisplayName : null,
                            t.Category.Name,
                            t.CreatedAtUtc,
                            t.UpdatedAtUtc,
                            t.ResolvedAtUtc,
                            t.ClosedAtUtc,
                            t.TicketReplies
                                .Where(r => canViewAllTickets || !r.IsInternal)
                                .OrderBy(r => r.CreatedAtUtc)
                                .Select(r => new TicketReplyDto(
                                r.Id,
                                r.Author.DisplayName,
                                r.Author.Role,
                                r.Body,
                                r.IsInternal,
                                r.CreatedAtUtc)).ToList(),
                            t.TicketEvents
                                .OrderBy(e => e.Revision)
                                .Select(e => new TicketEventDto(
                                e.Id,
                                e.Actor.DisplayName,
                                e.Kind,
                                e.StatusBefore,
                                e.StatusAfter,
                                e.AssigneeBefore != null ? e.AssigneeBefore.DisplayName : null,
                                e.AssigneeAfter != null ? e.AssigneeAfter.DisplayName : null,
                                e.PriorityBefore,
                                e.PriorityAfter,
                                e.OccurredAtUtc)).ToList()))
                        .FirstOrDefaultAsync(cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        return ticket;
    }
}