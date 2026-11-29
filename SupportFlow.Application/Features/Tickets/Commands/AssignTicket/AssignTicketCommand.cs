using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Commands.AssignTicket;

public sealed record AssignTicketCommand(int TicketId, int AssigneeId) : ICommand;