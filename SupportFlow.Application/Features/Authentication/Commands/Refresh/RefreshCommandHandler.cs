using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Features.Authentication.Common;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Features.Authentication.Commands.Refresh;

public sealed class RefreshCommandHandler(IApplicationDbContext context, IAccessTokenGenerator accessTokenGenerator, IRefreshTokenGenerator refreshTokenGenerator) : ICommandHandler<RefreshCommand, AuthenticationResult>
{
    public async Task<Result<AuthenticationResult>> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = refreshTokenGenerator.Hash(request.RefreshToken);

        var token = await context.RefreshTokens
            .Include(rt => rt.User)
            .SingleOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        var now = DateTime.UtcNow;

        if (token is null || !token.User.IsActive)
            return RefreshTokenErrors.InvalidToken;

        var consumeResult = token.Consume(now);

        if (consumeResult.IsFailure)
            return consumeResult.Error;

        var accessTokenResult = accessTokenGenerator.Generate(token.User);

        var refreshTokenResult = refreshTokenGenerator.Generate();

        var refreshToken = RefreshToken.Create(token.UserId, refreshTokenResult.Hash, refreshTokenResult.IssuedAtUtc.UtcDateTime, refreshTokenResult.ExpiresAtUtc.UtcDateTime, token.Id);

        context.RefreshTokens.Add(refreshToken);

        await context.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessTokenResult.Value, accessTokenResult.ExpiresAtUtc, refreshTokenResult.Value, refreshTokenResult.ExpiresAtUtc);
    }
}