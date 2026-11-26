using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace SupportFlow.Api.ExceptionHandlers;

internal sealed class ValidationExceptionHandler
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
            return false;

        var errors = validationException.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(e => e.ErrorMessage)
                    .Distinct()
                    .ToArray());

        await Results.ValidationProblem(errors)
            .ExecuteAsync(httpContext);

        return true;
    }
}