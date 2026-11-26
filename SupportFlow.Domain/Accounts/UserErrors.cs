using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Accounts;

public static class UserErrors
{
    public static readonly Error EmailRequired = Error.Validation(
        "User.EmailRequired",
        "Email is required.");

    public static readonly Error DisplayNameRequired = Error.Validation(
        "User.DisplayNameRequired",
        "Display name is required.");

    public static readonly Error EmailAlreadyExists = Error.Conflict(
        "User.EmailAlreadyExists",
        "A user with the provided email address already exists.");
}