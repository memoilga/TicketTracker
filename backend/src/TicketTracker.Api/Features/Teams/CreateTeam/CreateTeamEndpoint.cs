using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Teams.CreateTeam;

public static class CreateTeamEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/teams", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<CreateTeamRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(CreateTeamRequest request, CreateTeamHandler handler, CancellationToken cancellationToken)
    {
        Result<TeamResponse> result = await handler.HandleAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        TeamResponse team = result.Value!;
        return Results.Created($"/api/teams/{team.Id}", team);
    }
}
