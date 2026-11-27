using SupportFlow.Domain.Accounts;

namespace SupportFlow.Application.Common.Abstractions.Authentication;

public interface IAccessTokenGenerator
{
    AccessToken Generate(User user);
}