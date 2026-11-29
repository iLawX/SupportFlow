using SupportFlow.Domain.Accounts;

namespace SupportFlow.Domain.Tickets;

public sealed class TicketReply
{
    public int Id { get; private set; }
    public int TicketId { get; private set; }
    public int Revision { get; private set; }
    public int AuthorId { get; private set; }
    public bool IsInternal { get; private set; }
    public string Body { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }
    public User Author { get; private set; } = null!;
    public Ticket Ticket { get; private set; } = null!;

    private TicketReply() { }

    internal TicketReply(Ticket ticket, int authorId, string body, bool isInternal, DateTime createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(authorId);
        ArgumentException.ThrowIfNullOrEmpty(body);

        Ticket = ticket;
        TicketId = ticket.Id;
        Revision = ticket.Revision;
        AuthorId = authorId;
        Body = body.Trim();
        IsInternal = isInternal;
        CreatedAtUtc = createdAtUtc;
    }
}