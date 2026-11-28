using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Accounts;

public sealed class RefreshToken
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int? PreviousTokenId { get; private set; }
    public byte[] TokenHash { get; private set; } = null!;
    public DateTime IssuedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? ConsumedAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public User User { get; private set; } = null!;

    private RefreshToken() { }

    public static RefreshToken Create(int userId, byte[] tokenHash, DateTime issuedAtUtc, DateTime expiresAtUtc, int? previousTokenId = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        ArgumentNullException.ThrowIfNull(tokenHash);

        if (tokenHash.Length != 32)
            throw new ArgumentException("Token hash must be 32 bytes.", nameof(tokenHash));

        if (expiresAtUtc <= issuedAtUtc)
            throw new ArgumentException("Expiration must be after issuance.", nameof(expiresAtUtc));

        if (previousTokenId is <= 0)
            throw new ArgumentOutOfRangeException(nameof(previousTokenId));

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

    public bool IsExpired(DateTime utcNow) => ExpiresAtUtc <= utcNow;

    public bool IsActive(DateTime utcNow) => !IsConsumed && !IsRevoked && !IsExpired(utcNow);

    public Result Consume(DateTime utcNow)
    {
        if (!IsActive(utcNow))
            return RefreshTokenErrors.InvalidToken;

        ConsumedAtUtc = utcNow;

        return Result.Success();
    }

    public void Revoke(DateTime utcNow)
    {
        RevokedAtUtc ??= utcNow;
    }
}