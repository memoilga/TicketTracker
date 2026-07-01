using FluentValidation;

namespace TicketTracker.Api.Features.Auth.SignUp;

public sealed class SignUpValidator : AbstractValidator<SignUpRequest>
{
    public const int MinimumPasswordLength = 8;
    public const int MaximumPasswordLength = 256;

    public SignUpValidator()
    {
        RuleFor(request => request.Email).ValidEmail();
        RuleFor(request => request.Password)
            .NotEmpty().WithMessage("Password must not be empty.")
            .MinimumLength(MinimumPasswordLength).WithMessage($"Password must be at least {MinimumPasswordLength} characters.")
            .MaximumLength(MaximumPasswordLength).WithMessage($"Password must be at most {MaximumPasswordLength} characters.");
    }
}
