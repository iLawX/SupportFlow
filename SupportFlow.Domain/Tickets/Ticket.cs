using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Categories;

namespace SupportFlow.Domain.Tickets;

public sealed class Ticket
{
    public int Id { get; private set; }
    public int RequesterId { get; private set; }
    public int? AssigneeId { get; private set; }
    public byte CategoryId { get; private set; }
    public string Subject { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public TicketStatus Status { get; private set; }
    public TicketPriority Priority { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public DateTime? ResolvedAtUtc { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }
    public int Revision { get; private set; }
    public byte[] Version { get; private set; } = null!;
    public User? Assignee { get; private set; }
    public Category Category { get; private set; } = null!;
    public User Requester { get; private set; } = null!;
    private readonly List<TicketEvent> _ticketEvents = [];
    public IReadOnlyList<TicketEvent> TicketEvents => _ticketEvents.AsReadOnly();
    private readonly List<TicketReply> _ticketReplies = [];
    public IReadOnlyList<TicketReply> TicketReplies => _ticketReplies.AsReadOnly();

    private Ticket() { }
}