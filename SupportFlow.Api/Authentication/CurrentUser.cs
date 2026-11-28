using SupportFlow.Application.Common.Abstractions.Authentication;
using System.IdentityModel.Tokens.Jwt;

namespace SupportFlow.Api.Authentication;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public int UserId
    {
        get
        {
            var userIdClaim = httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                throw new InvalidOperationException("Invalid user ID claim.");

            return userId;
        }
    }
}