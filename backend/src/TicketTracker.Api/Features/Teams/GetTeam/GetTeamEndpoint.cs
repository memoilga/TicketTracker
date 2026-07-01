using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Teams.GetTeam;

public static class GetTeamEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/teams/{id:guid}", HandleAsync)
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, GetTeamHandler handler, CancellationToken cancellationToken)
    {
        Result<TeamResponse> result = await handler.HandleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
