using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Tickets;

public static class TicketErrors
{
    public static readonly Error InvalidRequesterId = Error.Validation(
        "Ticket.InvalidRequesterId",
        "Requester ID must be a positive integer.");

    public static readonly Error InvalidCategoryId = Error.Validation(
        "Ticket.InvalidCategoryId",
        "Category ID must be a positive integer.");

    public static readonly Error SubjectRequired = Error.Validation(
        "Ticket.SubjectRequired",
        "Subject cannot be empty.");

    public static readonly Error DescriptionRequired = Error.Validation(
        "Ticket.DescriptionRequired",
        "Description cannot be empty.");

    public static readonly Error InvalidPriority = Error.Validation(
        "Ticket.InvalidPriority",
        "Ticket priority is invalid.");

    public static readonly Error NotFound = Error.NotFound(
        "Ticket.NotFound",
        "The ticket was not found.");

    public static readonly Error InvalidStatusTransition = Error.Conflict(
        "Ticket.InvalidStatusTransition",
        "The requested action is not allowed in the current ticket status.");

    public static readonly Error PriortiyUnchanged = Error.Conflict(
        "Ticket.PriorityUnchanged",
        "The ticket already has the specified priority.");

    public static readonly Error AssigneeUnchanged = Error.Conflict(
        "Ticket.AssigneeUnchanged",
        "The ticket is already assigned to the specified user.");

    public static readonly Error AssigneeNotFound = Error.NotFound(
    "Ticket.AssigneeNotFound",
    "The specified assignee was not found.");

    public static readonly Error AssigneeInactive = Error.Conflict(
        "Ticket.AssigneeInactive",
        "The specified assignee is inactive.");

    public static readonly Error ReplyBodyRequired = Error.Validation(
        "Ticket.ReplyBodyRequired",
        "Reply body cannot be empty.");

    public static readonly Error TicketClosed = Error.Conflict(
        "Ticket.TicketClosed",
        "The ticket is closed and cannot be modified.");
}