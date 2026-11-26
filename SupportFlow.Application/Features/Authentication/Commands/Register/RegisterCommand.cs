using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Authentication.Commands.Register;

public sealed record RegisterCommand(string Email, string DisplayName, string Password) : ICommand<int>;