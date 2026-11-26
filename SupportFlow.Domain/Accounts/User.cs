using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Accounts;

public sealed class User
{
    public int Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string NormalizedEmail { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private User() { }

    public static Result<User> Create(string email, string displayName, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email))
            return UserErrors.EmailRequired;

        if (string.IsNullOrWhiteSpace(displayName))
            return UserErrors.DisplayNameRequired;

        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return new User
        {
            Email = email.Trim(),
            NormalizedEmail = email.Trim().ToUpperInvariant(),
            DisplayName = displayName.Trim(),
            PasswordHash = passwordHash,
            IsActive = true
        };
    }
}