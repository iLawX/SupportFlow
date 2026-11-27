namespace SupportFlow.Application.Features.Authentication.Common;

public sealed record AuthenticationResult(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken, DateTimeOffset RefreshTokenExpiresAtUtc);