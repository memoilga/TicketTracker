using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Epics.DeleteEpic;

public static class DeleteEpicEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/epics/{id:guid}", HandleAsync)
            .WithCsrfProtection()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, DeleteEpicHandler handler, CancellationToken cancellationToken)
    {
        Result result = await handler.HandleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.NoContent();
    }
}
