using SupportFlow.Domain.Accounts;

namespace SupportFlow.Domain.Tickets;

public sealed class TicketEvent
{
    public int Id { get; private set; }
    public int TicketId { get; private set; }
    public int Revision { get; private set; }
    public int ActorId { get; private set; }
    public TicketEventKind Kind { get; private set; }
    public byte? StatusBefore { get; private set; }
    public byte StatusAfter { get; private set; }
    public int? AssigneeBeforeId { get; private set; }
    public int? AssigneeAfterId { get; private set; }
    public byte? PriorityBefore { get; private set; }
    public byte PriorityAfter { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public User Actor { get; private set; } = null!;
    public User? AssigneeAfter { get; private set; }
    public User? AssigneeBefore { get; private set; }
    public Ticket Ticket { get; private set; } = null!;

    private TicketEvent() { }
}