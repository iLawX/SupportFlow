using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Queries.GetTicketById;

public sealed record GetTicketByIdQuery(int TicketId) : IQuery<GetTicketByIdResponse>;