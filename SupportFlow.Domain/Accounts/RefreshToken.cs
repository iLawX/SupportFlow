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
}