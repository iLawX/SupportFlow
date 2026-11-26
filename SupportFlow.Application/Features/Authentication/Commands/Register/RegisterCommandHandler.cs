using SupportFlow.Application.Common.Abstractions.Authentication;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Features.Authentication.Commands.Register;

public sealed class RegisterCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher) : ICommandHandler<RegisterCommand, int>
{
    public async Task<Result<int>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();

        var emailExists = context.Users.Any(u => u.NormalizedEmail == normalizedEmail);

        if (emailExists)
            return UserErrors.EmailAlreadyExists;

        var passwordHash = passwordHasher.Hash(request.Password.Trim());

        var result = User.Create(request.Email, request.DisplayName, passwordHash);

        if (result.IsFailure)
            return result.Error;

        var user = result.Value;

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}