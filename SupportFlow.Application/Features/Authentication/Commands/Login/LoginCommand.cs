using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Features.Authentication.Common;

namespace SupportFlow.Application.Features.Authentication.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthenticationResult>;
