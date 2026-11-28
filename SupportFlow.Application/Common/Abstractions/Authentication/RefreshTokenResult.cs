namespace SupportFlow.Application.Common.Abstractions.Authentication;

public sealed record RefreshTokenResult(string Value, byte[] Hash, DateTimeOffset IssuedAtUtc, DateTimeOffset ExpiresAtUtc);