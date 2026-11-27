namespace SupportFlow.Application.Common.Abstractions.Authentication;

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAtUtc);