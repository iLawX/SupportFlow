using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Commands.ReopenTicket;

public sealed record ReopenTicketCommand(int TicketId, string Body) : ICommand;