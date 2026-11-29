using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTicketById;

public sealed record TicketEventDto(int Id, string ActorName, TicketEventKind EventKind, TicketStatus? StatusBefore, TicketStatus StatusAfter, string? AssigneeBeforeName, string? AssigneeAfterName, TicketPriority? PriorityBefore, TicketPriority PriorityAfter, DateTime OccurredAtUtc);