using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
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

        if (user is null)
            return AuthenticationErrors.InvalidCredentials;

        var isPasswordValid = passwordHasher.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
            return AuthenticationErrors.InvalidCredentials;

        if (!user.IsActive)
            return AuthenticationErrors.InvalidCredentials;

        var accessToken = accessTokenGenerator.Generate(user);

        var generatedRefreshToken = refreshTokenGenerator.Generate();

        var refreshTokenResult = RefreshToken.Create(user.Id, generatedRefreshToken.Hash, generatedRefreshToken.IssuedAtUtc.UtcDateTime, generatedRefreshToken.ExpiresAtUtc.UtcDateTime);

        if (refreshTokenResult.IsFailure)
            return refreshTokenResult.Error;

        context.RefreshTokens.Add(refreshTokenResult.Value);

        await context.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessToken.Value, accessToken.ExpiresAtUtc, generatedRefreshToken.Value, generatedRefreshToken.ExpiresAtUtc);
    }
}