using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Tickets.ListTickets;

public static class ListTicketsEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/teams/{teamId:guid}/tickets", HandleAsync)
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(
        Guid teamId,
        string? type,
        Guid? epicId,
        string? search,
        ListTicketsHandler handler,
        CancellationToken cancellationToken)
    {
        Result<List<TicketResponse>> result = await handler.HandleAsync(teamId, type, epicId, search, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
