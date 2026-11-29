using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Commands.ClaimTicket;

public sealed record ClaimTicketCommand(int TicketId) : ICommand;