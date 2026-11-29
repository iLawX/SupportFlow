using SupportFlow.Domain.Accounts;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTicketById;

public sealed record TicketReplyDto(int Id, string AuthorName, UserRole AuthorRole, string Body, bool IsInternal, DateTime CreatedAtUtc);