using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Commands.ResolveTicket;

public sealed record ResolveTicketCommand(int TicketId, string Body) : ICommand;