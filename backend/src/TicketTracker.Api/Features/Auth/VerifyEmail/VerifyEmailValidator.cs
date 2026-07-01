using FluentValidation;

namespace TicketTracker.Api.Features.Auth.VerifyEmail;

public sealed class VerifyEmailValidator : AbstractValidator<VerifyEmailRequest>
{
    public VerifyEmailValidator()
    {
        RuleFor(request => request.Token).NotEmpty().WithMessage("Token must not be empty.");
    }
}
