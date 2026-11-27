using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Features.Authentication.Common;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Features.Authentication.Commands.Login;

public sealed class LoginCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher, IAccessTokenGenerator accessTokenGenerator) : ICommandHandler<LoginCommand, AuthenticationResult>
{
    public async Task<Result<AuthenticationResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();

        var user = await context.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

        if (user is null)
            return AuthenticationErrors.InvalidCredentials;

        var isPasswordValid = passwordHasher.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
            return AuthenticationErrors.InvalidCredentials;

        AccessToken accessToken = accessTokenGenerator.Generate(user);

        return new AuthenticationResult(accessToken.Value, accessToken.ExpiresAtUtc);
    }
}