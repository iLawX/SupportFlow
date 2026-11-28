using Microsoft.EntityFrameworkCore;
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

        var emailExists = await context.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

        if (emailExists)
            return UserErrors.EmailAlreadyExists;

        var passwordHash = passwordHasher.Hash(request.Password);

        var userResult = User.Create(request.Email, request.DisplayName, passwordHash);

        if (userResult.IsFailure)
            return userResult.Error;

        var user = userResult.Value;

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}