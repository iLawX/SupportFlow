namespace SupportFlow.Application.Common.Abstractions.Authentication;

public sealed record AccessTokenResult(string Value, DateTimeOffset ExpiresAtUtc);