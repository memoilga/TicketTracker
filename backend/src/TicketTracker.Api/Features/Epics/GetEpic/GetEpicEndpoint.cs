using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Epics.GetEpic;

public static class GetEpicEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/epics/{id:guid}", HandleAsync)
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, GetEpicHandler handler, CancellationToken cancellationToken)
    {
        Result<EpicResponse> result = await handler.HandleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
