using FluentValidation;

namespace TicketTracker.Api.Features.Auth.ResendVerification;

public sealed class ResendVerificationValidator : AbstractValidator<ResendVerificationRequest>
{
    public ResendVerificationValidator()
    {
        RuleFor(request => request.Email).ValidEmail();
    }
}
