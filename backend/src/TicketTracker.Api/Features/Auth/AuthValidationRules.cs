using FluentValidation;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Auth;

public static class AuthValidationRules
{
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Email must not be empty.")
            .MaximumLength(User.MaxEmailLength).WithMessage($"Email must be at most {User.MaxEmailLength} characters.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .Must(DoesNotContainLineBreaks).WithMessage("Email must not contain line break characters.");
    }

    private static bool DoesNotContainLineBreaks(string value)
    {
        return !value.Contains('\r') && !value.Contains('\n');
    }
}
