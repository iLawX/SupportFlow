using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Accounts;

public sealed class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? PreviousTokenId { get; set; }
    public byte[] TokenHash { get; set; } = null!;
    public DateTime IssuedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }

    private RefreshToken() { }

    public static Result<RefreshToken> Create(int userId, byte[] tokenHash, DateTime issuedAtUtc, DateTime expiresAtUtc, int? previousTokenId = null)
    {
        if (userId <= 0)
            return RefreshTokenErrors.InvalidUserId;

        if (tokenHash == null || tokenHash.Length == 0)
            return RefreshTokenErrors.TokenHashRequired;

        if (expiresAtUtc <= issuedAtUtc)
            return RefreshTokenErrors.InvalidExpiration;

        return new RefreshToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            IssuedAtUtc = issuedAtUtc,
            ExpiresAtUtc = expiresAtUtc,
            PreviousTokenId = previousTokenId
        };
    }

    public bool IsConsumed => ConsumedAtUtc.HasValue;

    public bool IsRevoked => RevokedAtUtc.HasValue;

    public bool IsExpired(DateTime utcNow)
        => ExpiresAtUtc <= utcNow;

    public bool IsActive(DateTime utcNow)
        => !IsConsumed
            && !IsRevoked
            && !IsExpired(utcNow);

    public Result Consume(DateTime utcNow)
    {
        if (!IsActive(utcNow))
            return RefreshTokenErrors.NotActive;

        ConsumedAtUtc = utcNow;

        return Result.Success();
    }

    public void Revoke(DateTime utcNow)
    {
        if (!IsActive(utcNow))
            return;

        RevokedAtUtc = utcNow;
    }
}