using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTickets;

public sealed record GetTicketsResponse(int Id, string Subject, TicketStatus Status, TicketPriority Priority, string RequesterName, string? AssigneeName, string CategoryName, DateTime CreatedAtUtc, DateTime UpdatedAtUtc);