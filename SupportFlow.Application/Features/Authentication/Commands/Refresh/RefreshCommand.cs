using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Features.Authentication.Common;

namespace SupportFlow.Application.Features.Authentication.Commands.Refresh;

public sealed record RefreshCommand(string RefreshToken) : ICommand<AuthenticationResult>;