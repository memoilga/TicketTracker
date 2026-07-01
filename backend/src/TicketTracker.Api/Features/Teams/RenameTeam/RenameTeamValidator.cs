using FluentValidation;
using TicketTracker.Api.Infrastructure;

namespace TicketTracker.Api.Features.Teams.RenameTeam;

public sealed class RenameTeamValidator : AbstractValidator<RenameTeamRequest>
{
    public RenameTeamValidator()
    {
        RuleFor(request => request.Name).NotBlank("Team name must not be empty.");
    }
}
