using FluentValidation;
using TicketTracker.Api.Infrastructure;

namespace TicketTracker.Api.Features.Teams.CreateTeam;

public sealed class CreateTeamValidator : AbstractValidator<CreateTeamRequest>
{
    public CreateTeamValidator()
    {
        RuleFor(request => request.Name).NotBlank("Team name must not be empty.");
    }
}
