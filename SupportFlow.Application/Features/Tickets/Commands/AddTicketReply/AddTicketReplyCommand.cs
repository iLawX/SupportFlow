using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Commands.AddTicketReply;

public sealed record AddTicketReplyCommand(int TicketId, string Body) : ICommand;