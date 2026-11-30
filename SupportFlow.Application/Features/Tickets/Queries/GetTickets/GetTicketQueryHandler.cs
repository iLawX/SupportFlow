using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Application.Common.Models;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTickets;

public sealed class GetTicketQueryHandler(IApplicationDbContext context, ICurrentUser currentUser) : IQueryHandler<GetTicketQuery, PaginatedList<GetTicketsResponse>>
{
    public async Task<Result<PaginatedList<GetTicketsResponse>>> Handle(GetTicketQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, cancellationToken);

        if (user is null || !user.IsActive)
            return AuthenticationErrors.Unauthorized;

        var canViewAllTickets = user.Role is (UserRole.Agent or UserRole.Admin);

        var ticketsQuery = context.Tickets
            .Where(t => t.RequesterId == currentUser.UserId || canViewAllTickets);

        if (!string.IsNullOrWhiteSpace(request.Subject))
            ticketsQuery = ticketsQuery.Where(t => t.Subject.Contains(request.Subject));

        if (request.Status is not null)
            ticketsQuery = ticketsQuery.Where(t => t.Status == request.Status);

        if (request.Priority is not null)
            ticketsQuery = ticketsQuery.Where(t => t.Priority == request.Priority);

        if (!string.IsNullOrWhiteSpace(request.AssigneeName))
            ticketsQuery = ticketsQuery.Where(t => t.Assignee != null && t.Assignee.DisplayName.Contains(request.AssigneeName));

        var totalCount = await ticketsQuery.CountAsync(cancellationToken);

        var tickets = await ticketsQuery
            .OrderByDescending(t => t.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new GetTicketsResponse
            (
                t.Id,
                t.Subject,
                t.Status,
                t.Priority,
                t.Requester.DisplayName,
                t.Assignee != null ? t.Assignee.DisplayName : null,
                t.Category.Name,
                t.CreatedAtUtc,
                t.UpdatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return new PaginatedList<GetTicketsResponse>
        (
            tickets,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}