using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Accounts;

public static class RefreshTokenErrors
{
    public static readonly Error InvalidToken =
        Error.Validation(
            "RefreshToken.InvalidToken",
            "The refresh token is invalid.");
}