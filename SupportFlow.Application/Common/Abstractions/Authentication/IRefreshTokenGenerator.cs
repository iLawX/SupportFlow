namespace SupportFlow.Application.Common.Abstractions.Authentication;

public interface IRefreshTokenGenerator
{
    RefreshTokenResult Generate();
    byte[] Hash(string token);
}