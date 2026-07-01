using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Teams.DeleteTeam;

public static class DeleteTeamEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/teams/{id:guid}", HandleAsync)
            .WithCsrfProtection()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, DeleteTeamHandler handler, CancellationToken cancellationToken)
    {
        Result result = await handler.HandleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.NoContent();
    }
}
