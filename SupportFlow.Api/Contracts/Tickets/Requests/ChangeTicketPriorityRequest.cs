using SupportFlow.Domain.Tickets;

namespace SupportFlow.Api.Contracts.Tickets.Requests;

public sealed record ChangeTicketPriorityRequest(TicketPriority NewPriority);