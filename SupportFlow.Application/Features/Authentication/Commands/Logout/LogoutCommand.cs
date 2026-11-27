using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Authentication.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : ICommand;