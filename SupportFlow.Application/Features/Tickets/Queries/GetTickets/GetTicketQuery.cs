using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Models;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTickets;

public sealed record GetTicketQuery(int PageNumber = 1, int PageSize = 10, string? Subject = null, TicketStatus? Status = null, TicketPriority? Priority = null, string? AssigneeName = null) : IQuery<PaginatedList<GetTicketsResponse>>;