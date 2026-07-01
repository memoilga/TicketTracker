using TicketTracker.Api.Infrastructure;

namespace TicketTracker.Api.Features.Teams.ListTeams;

public static class ListTeamsEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/teams", HandleAsync)
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(ListTeamsHandler handler, CancellationToken cancellationToken)
    {
        List<TeamResponse> teams = await handler.HandleAsync(cancellationToken);
        return Results.Ok(teams);
    }
}
