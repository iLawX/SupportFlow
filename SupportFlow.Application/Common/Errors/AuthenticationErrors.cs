using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Common.Errors;

public static class AuthenticationErrors
{
    public static readonly Error InvalidCredentials = Error.Unauthorized(
        "Authentication.InvalidCredentials",
        "Invalid email or password.");

    public static readonly Error Unauthorized = Error.Unauthorized(
        "Authentication.Unauthorized",
        "Authentication is required.");
}