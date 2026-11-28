using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Features.Tickets.Commands.CreateTicket;

public sealed record CreateTicketCommand(byte CategoryId, string Subject, string Description, TicketPriority Priority) : ICommand<Ticket>;