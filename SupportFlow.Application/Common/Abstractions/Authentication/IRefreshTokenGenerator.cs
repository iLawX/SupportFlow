namespace SupportFlow.Application.Common.Abstractions.Authentication;

public interface IRefreshTokenGenerator
{
    GeneratedRefreshToken Generate();
}
