using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Tickets.Commands.AddTicketNote;

public sealed record AddTicketNoteCommand(int TicketId, string Body) : ICommand;