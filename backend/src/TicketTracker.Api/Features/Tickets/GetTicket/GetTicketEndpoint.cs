using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Tickets.GetTicket;

public static class GetTicketEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/tickets/{id:guid}", HandleAsync)
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, GetTicketHandler handler, CancellationToken cancellationToken)
    {
        Result<TicketResponse> result = await handler.HandleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
