using Isopoh.Cryptography.Argon2;
using SupportFlow.Application.Common.Abstractions.Authentication;

namespace SupportFlow.Infrastructure.Authentication;

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return Argon2.Hash(password);
    }

    public bool Verify(string password, string passwordHash)
    {
        return Argon2.Verify(passwordHash, password);
    }
}