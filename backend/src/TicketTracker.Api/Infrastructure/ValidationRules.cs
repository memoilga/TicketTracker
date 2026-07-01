using FluentValidation;

namespace TicketTracker.Api.Infrastructure;

public static class ValidationRules
{
    public static IRuleBuilderOptions<T, string> NotBlank<T>(this IRuleBuilder<T, string> ruleBuilder, string message)
    {
        return ruleBuilder
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage(message);
    }
}
