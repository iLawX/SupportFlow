using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Features.Authentication.Commands.Logout;

public sealed class LogoutCommandHandler(IApplicationDbContext context, IRefreshTokenGenerator refreshTokenGenerator) : ICommandHandler<LogoutCommand>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = refreshTokenGenerator.Hash(request.RefreshToken);

        var token = await context.RefreshTokens
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);

        var now = DateTime.UtcNow;

        if (token is null || !token.IsActive(now))
            return Result.Success();

        token.Revoke(now);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}