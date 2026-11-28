using SupportFlow.Domain.Accounts;

namespace SupportFlow.Domain.Tickets;

public sealed class TicketEvent
{
    public int Id { get; private set; }
    public int TicketId { get; private set; }
    public int Revision { get; private set; }
    public int ActorId { get; private set; }
    public TicketEventKind Kind { get; private set; }
    public TicketStatus? StatusBefore { get; private set; }
    public TicketStatus StatusAfter { get; private set; }
    public int? AssigneeBeforeId { get; private set; }
    public int? AssigneeAfterId { get; private set; }
    public TicketPriority? PriorityBefore { get; private set; }
    public TicketPriority PriorityAfter { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public User Actor { get; private set; } = null!;
    public User? AssigneeAfter { get; private set; }
    public User? AssigneeBefore { get; private set; }
    public Ticket Ticket { get; private set; } = null!;

    private TicketEvent() { }

    internal TicketEvent(Ticket ticket, int actorId, TicketEventKind kind, TicketStatus? statusBefore, int? assigneeBeforeId, TicketPriority? priorityBefore, DateTime occuredAtUtc)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actorId);

        Ticket = ticket;
        TicketId = ticket.Id;
        Revision = ticket.Revision;
        ActorId = actorId;
        Kind = kind;

        StatusBefore = statusBefore;
        StatusAfter = ticket.Status;

        AssigneeBeforeId = assigneeBeforeId;
        AssigneeAfterId = ticket.AssigneeId;

        PriorityBefore = priorityBefore;
        PriorityAfter = ticket.Priority;

        OccurredAtUtc = occuredAtUtc;
    }
}