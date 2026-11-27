using Microsoft.Extensions.Options;
using SupportFlow.Application.Common.Abstractions.Authentication;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace SupportFlow.Infrastructure.Authentication;

internal sealed class RefreshTokenGenerator(IOptions<RefreshTokenOptions> options) : IRefreshTokenGenerator
{
    private readonly RefreshTokenOptions _options = options.Value;

    public GeneratedRefreshToken Generate()
    {
        var value = Base64Url.EncodeToString(
            RandomNumberGenerator.GetBytes(32));

        var hash = Hash(value);

        var issuedAtUtc = DateTimeOffset.UtcNow;

        var expiresAtUtc = issuedAtUtc.AddDays(_options.ExpirationDays);

        return new GeneratedRefreshToken(
            value,
            hash,
            issuedAtUtc,
            expiresAtUtc);
    }
    public byte[] Hash(string token)
    {
        return SHA256.HashData(Encoding.UTF8.GetBytes(token));
    }
}
