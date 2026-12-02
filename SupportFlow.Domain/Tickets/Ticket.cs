using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Categories;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Tickets;

public sealed class Ticket
{
    public const int MaxSubjectLength = 160;
    public const int MaxDescriptionLength = 4000;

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

    public static Result<Ticket> Create(int requesterId, byte categoryId, string subject, string description, TicketPriority priority)
    {
        if (requesterId <= 0)
            return TicketErrors.InvalidRequesterId;

        if (categoryId <= 0)
            return TicketErrors.InvalidCategoryId;

        if (string.IsNullOrWhiteSpace(subject))
            return TicketErrors.SubjectRequired;

        if (string.IsNullOrWhiteSpace(description))
            return TicketErrors.DescriptionRequired;

        if (!Enum.IsDefined(priority))
            return TicketErrors.InvalidPriority;

        var now = DateTime.UtcNow;

        var ticket = new Ticket
        {
            RequesterId = requesterId,
            CategoryId = categoryId,
            Subject = subject.Trim(),
            Description = description.Trim(),
            Status = TicketStatus.Open,
            Priority = priority,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Revision = 1
        };

        ticket.AddEvent(requesterId, TicketEventKind.Created, null, null, null);

        return ticket;
    }

    public Result ChangePriority(int actorId, TicketPriority newPriority)
    {
        if (!Enum.IsDefined(newPriority))
            return TicketErrors.InvalidPriority;

        if (Status is not (TicketStatus.Open or TicketStatus.InProgress))
            return TicketErrors.InvalidStatusTransition;

        if (Priority == newPriority)
            return TicketErrors.PriortiyUnchanged;

        var priorityBefore = Priority;

        Priority = newPriority;
        UpdatedAtUtc = DateTime.UtcNow;
        Revision++;

        AddEvent(actorId, TicketEventKind.PriorityChanged, Status, AssigneeId, priorityBefore);

        return Result.Success();
    }

    public Result Claim(int assigneeId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(assigneeId);

        if (Status is not TicketStatus.Open)
            return TicketErrors.InvalidStatusTransition;

        var statusBefore = Status;
        var assigneeBeforeId = AssigneeId;

        Status = TicketStatus.InProgress;
        AssigneeId = assigneeId;
        UpdatedAtUtc = DateTime.UtcNow;
        Revision++;

        AddEvent(assigneeId, TicketEventKind.Assigned, statusBefore, assigneeBeforeId, Priority);

        return Result.Success();
    }

    public Result Assign(int actorId, int assigneeId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actorId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(assigneeId);

        if (Status is not (TicketStatus.Open or TicketStatus.InProgress))
            return TicketErrors.InvalidStatusTransition;

        if (AssigneeId == assigneeId)
            return TicketErrors.AssigneeUnchanged;

        var statusBefore = Status;
        var assigneeBeforeId = AssigneeId;

        var kind = Status == TicketStatus.Open ? TicketEventKind.Assigned : TicketEventKind.Reassigned;

        AssigneeId = assigneeId;
        Status = TicketStatus.InProgress;
        UpdatedAtUtc = DateTime.UtcNow;
        Revision++;

        AddEvent(actorId, kind, statusBefore, assigneeBeforeId, Priority);

        return Result.Success();
    }

    public Result AddReply(int authorId, string body)
    {
        return AddReplyCore(authorId, body, false);
    }

    public Result AddNote(int authorId, string body)
    {
        return AddReplyCore(authorId, body, true);
    }

    public Result Resolve(int actorId, string body)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actorId);

        if (Status != TicketStatus.InProgress)
            return TicketErrors.InvalidStatusTransition;

        if (string.IsNullOrWhiteSpace(body))
            return TicketErrors.ReplyBodyRequired;

        var statusBefore = Status;

        Status = TicketStatus.Resolved;
        UpdatedAtUtc = DateTime.UtcNow;
        ResolvedAtUtc = UpdatedAtUtc;
        Revision++;

        AddReply(actorId, body, false);
        AddEvent(actorId, TicketEventKind.Resolved, statusBefore, AssigneeId, Priority);

        return Result.Success();
    }

    public Result Reopen(int actorId, string body)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actorId);

        if (Status != TicketStatus.Resolved)
            return TicketErrors.InvalidStatusTransition;

        if (string.IsNullOrWhiteSpace(body))
            return TicketErrors.ReplyBodyRequired;

        var statusBefore = Status;
        var assigneeBeforeId = AssigneeId;

        Status = TicketStatus.Open;
        AssigneeId = null;
        ResolvedAtUtc = null;
        UpdatedAtUtc = DateTime.UtcNow;
        Revision++;

        AddReply(actorId, body, false);
        AddEvent(actorId, TicketEventKind.Reopened, statusBefore, assigneeBeforeId, Priority);

        return Result.Success();
    }

    public Result Close(int actorId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actorId);

        if (Status != TicketStatus.Resolved)
            return TicketErrors.InvalidStatusTransition;

        var statusBefore = Status;

        Status = TicketStatus.Closed;
        ClosedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = ClosedAtUtc.Value;
        Revision++;

        AddEvent(actorId, TicketEventKind.Closed, statusBefore, AssigneeId, Priority);

        return Result.Success();
    }

    private void AddEvent(int actorId, TicketEventKind kind, TicketStatus? statusBefore, int? assigneeBeforeId, TicketPriority? priorityBefore)
    {
        var ticketEvent = new TicketEvent(this, actorId, kind, statusBefore, assigneeBeforeId, priorityBefore);
        _ticketEvents.Add(ticketEvent);
    }

    private void AddReply(int authorId, string body, bool isInternal)
    {
        var reply = new TicketReply(this, authorId, body, isInternal);
        _ticketReplies.Add(reply);
    }

    private Result AddReplyCore(int authorId, string body, bool isInternal)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(authorId);

        if (Status is TicketStatus.Closed)
            return TicketErrors.TicketClosed;

        if (string.IsNullOrWhiteSpace(body))
            return TicketErrors.ReplyBodyRequired;

        UpdatedAtUtc = DateTime.UtcNow;
        Revision++;

        AddReply(authorId, body, isInternal);

        return Result.Success();
    }
}