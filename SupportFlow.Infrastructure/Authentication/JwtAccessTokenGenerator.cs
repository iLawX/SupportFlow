using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Domain.Accounts;
using System.Text;

namespace SupportFlow.Infrastructure.Authentication;

internal sealed class JwtAccessTokenGenerator(IOptions<JwtOptions> options) : IAccessTokenGenerator
{
    private readonly JwtOptions _options = options.Value;

    private readonly JsonWebTokenHandler _tokenHandler = new();

    private readonly SigningCredentials _signingCredentials = new(
        new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(options.Value.SecretKey)),
        SecurityAlgorithms.HmacSha256);

    public AccessToken Generate(User user)
    {
        var utcNow = DateTimeOffset.UtcNow;

        var expiresAtUtc = utcNow.AddMinutes(_options.AccessTokenExpirationMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expiresAtUtc.UtcDateTime,
            SigningCredentials = _signingCredentials,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                ["role"] = user.Role.ToString()
            }
        };

        var token = _tokenHandler
            .CreateToken(descriptor);

        return new AccessToken(token, expiresAtUtc);
    }
}