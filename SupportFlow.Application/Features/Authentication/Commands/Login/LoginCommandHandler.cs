using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Common.Errors;
using SupportFlow.Application.Features.Authentication.Common;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Features.Authentication.Commands.Login;

public sealed class LoginCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher, IAccessTokenGenerator accessTokenGenerator, IRefreshTokenGenerator refreshTokenGenerator) : ICommandHandler<LoginCommand, AuthenticationResult>
{
    public async Task<Result<AuthenticationResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();

        var user = await context.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

        // To do later: Hashing dummy password to prevent timing attacks. See: https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html#timing-attacks
        if (user is null)
            return AuthenticationErrors.InvalidCredentials;

        var isPasswordValid = passwordHasher.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid || !user.IsActive)
            return AuthenticationErrors.InvalidCredentials;

        var accessTokenResult = accessTokenGenerator.Generate(user);

        var refreshTokenResult = refreshTokenGenerator.Generate();

        var refreshToken = RefreshToken.Create(user.Id, refreshTokenResult.Hash, refreshTokenResult.IssuedAtUtc.UtcDateTime, refreshTokenResult.ExpiresAtUtc.UtcDateTime);

        context.RefreshTokens.Add(refreshToken);

        await context.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessTokenResult.Value, accessTokenResult.ExpiresAtUtc, refreshTokenResult.Value, refreshTokenResult.ExpiresAtUtc);
    }
}