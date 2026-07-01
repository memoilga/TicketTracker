using FluentValidation;

namespace TicketTracker.Api.Features.Auth.Login;

public sealed class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(request => request.Email).NotEmpty().WithMessage("Email must not be empty.");
        RuleFor(request => request.Password).NotEmpty().WithMessage("Password must not be empty.");
    }
}
