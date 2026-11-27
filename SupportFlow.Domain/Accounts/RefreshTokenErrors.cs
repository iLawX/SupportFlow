using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Accounts;

public static class RefreshTokenErrors
{
    public static readonly Error InvalidUserId =
        Error.Validation(
            "RefreshToken.InvalidUserId",
            "User ID must be greater than zero.");

    public static readonly Error TokenHashRequired =
        Error.Validation(
            "RefreshToken.TokenHashRequired",
            "Token hash is required.");

    public static readonly Error InvalidExpiration =
        Error.Validation(
            "RefreshToken.InvalidExpiration",
            "Expiration must be after the issued time.");

    public static readonly Error NotActive =
    Error.Validation(
        "RefreshToken.NotActive",
        "The refresh token is no longer active.");

    public static readonly Error InvalidToken =
        Error.Validation(
            "RefreshToken.InvalidToken",
            "The refresh token is invalid.");
}
