using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Teams.RenameTeam;

public static class RenameTeamEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/teams/{id:guid}", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<RenameTeamRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, RenameTeamRequest request, RenameTeamHandler handler, CancellationToken cancellationToken)
    {
        Result<TeamResponse> result = await handler.HandleAsync(id, request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
