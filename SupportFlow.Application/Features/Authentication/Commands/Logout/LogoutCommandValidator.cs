using FluentValidation;

namespace SupportFlow.Application.Features.Authentication.Commands.Logout;

public sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.")
            .Length(43).WithMessage("Refresh token must be 43 characters long.");
    }
}