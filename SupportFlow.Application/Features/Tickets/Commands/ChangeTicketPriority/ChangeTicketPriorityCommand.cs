using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.ChangeTicketPriority;

public sealed record ChangeTicketPriorityCommand(int TicketId, TicketPriority NewPriority) : ICommand;