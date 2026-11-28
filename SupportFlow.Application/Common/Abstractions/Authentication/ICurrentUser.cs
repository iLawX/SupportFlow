namespace SupportFlow.Application.Common.Abstractions.Authentication;

public interface ICurrentUser
{
    int UserId { get; }
}