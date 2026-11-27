using FluentValidation;

namespace SupportFlow.Application.Features.Authentication.Commands.Refresh;

public sealed class RefreshCommandValidator : AbstractValidator<RefreshCommand>
{
    public RefreshCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.")
            .Length(43).WithMessage("Refresh token must be 43 characters long.");
    }
}