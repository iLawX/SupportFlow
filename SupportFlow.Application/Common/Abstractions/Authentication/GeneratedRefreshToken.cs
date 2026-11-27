namespace SupportFlow.Application.Common.Abstractions.Authentication;

public sealed record GeneratedRefreshToken(string Value, byte[] Hash, DateTimeOffset IssuedAtUtc, DateTimeOffset ExpiresAtUtc);
