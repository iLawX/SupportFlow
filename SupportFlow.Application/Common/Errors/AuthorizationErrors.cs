using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Common.Errors;

public static class AuthorizationErrors
{
    public static readonly Error Forbidden = Error.Forbidden(
        "Authorization.Forbidden",
        "You do not have permission to perform this action.");
}