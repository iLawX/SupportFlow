using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTicketById;

public sealed record GetTicketByIdResponse(int Id, string Subject, string Description, TicketStatus Status, TicketPriority Priority, string RequesterName, string? AssigneeName, string CategoryName, DateTime CreatedAtUtc, DateTime UpdatedAtUtc, DateTime? ResolvedAtUtc, DateTime? ClosedAtUtc, IReadOnlyList<TicketReplyDto> Replies, IReadOnlyList<TicketEventDto> Events);