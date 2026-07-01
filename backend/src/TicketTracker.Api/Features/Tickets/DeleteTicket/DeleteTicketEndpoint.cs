using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Tickets.DeleteTicket;

public static class DeleteTicketEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/tickets/{id:guid}", HandleAsync)
            .WithCsrfProtection()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, DeleteTicketHandler handler, CancellationToken cancellationToken)
    {
        Result result = await handler.HandleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.NoContent();
    }
}
