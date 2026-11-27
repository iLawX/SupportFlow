using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Application.Features.Authentication.Common;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;
using System.Security.Cryptography;
using System.Text;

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

        if (token is null || !token.IsActive(now) || !token.User.IsActive)
            return RefreshTokenErrors.InvalidToken;

        var accessToken = accessTokenGenerator.Generate(token.User);

        var generatedRefreshToken = refreshTokenGenerator.Generate();

        var refreshTokenResult = RefreshToken.Create(token.UserId, generatedRefreshToken.Hash, generatedRefreshToken.IssuedAtUtc.UtcDateTime, generatedRefreshToken.ExpiresAtUtc.UtcDateTime, token.Id);

        if (refreshTokenResult.IsFailure)
            return refreshTokenResult.Error;

        var consumeResult = token.Consume(now);

        if (consumeResult.IsFailure)
            return consumeResult.Error;

        context.RefreshTokens.Add(refreshTokenResult.Value);

        await context.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessToken.Value, accessToken.ExpiresAtUtc, generatedRefreshToken.Value, generatedRefreshToken.ExpiresAtUtc);
    }
}