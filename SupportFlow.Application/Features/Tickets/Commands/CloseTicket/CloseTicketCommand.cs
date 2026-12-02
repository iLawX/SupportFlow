using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Commands.CloseTicket;

public sealed record CloseTicketCommand(int TicketId) : ICommand;