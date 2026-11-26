namespace SupportFlow.Domain.Tickets;

public enum TicketEventKind : byte
{
    Created = 1,
    Assigned = 2,
    Reassigned = 3,
    Resolved = 4,
    Reopened = 5,
    Closed = 6,
    PriorityChanged = 7
}