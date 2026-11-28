using SupportFlow.Domain.Accounts;

namespace SupportFlow.Application.Common.Abstractions.Authentication;

public interface IAccessTokenGenerator
{
    AccessTokenResult Generate(User user);
}